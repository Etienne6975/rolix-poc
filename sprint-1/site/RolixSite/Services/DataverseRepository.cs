using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using RolixSite.Models;

namespace RolixSite.Services;

/// <summary>Accès aux données ROLIX dans Dataverse (tables product, rlx_collection, site, lead, contact, incident).</summary>
public class DataverseRepository(DataverseClient dv, IMemoryCache cache) : IRolixRepository
{
    private static readonly TimeSpan CacheDuree = TimeSpan.FromMinutes(5);

    public bool EstConnecte => true;

    public Task<IReadOnlyList<Collection>> GetCollectionsAsync(CancellationToken ct = default) =>
        cache.GetOrCreateAsync<IReadOnlyList<Collection>>("collections", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuree;
            var rows = await dv.GetListAsync(
                "rlx_collections?$select=rlx_collectionid,rlx_name,rlx_description,rlx_positionnement" +
                "&$filter=statecode eq 0&$orderby=rlx_name", ct);
            return rows.Select(r => new Collection(
                r.Id("rlx_collectionid")!.Value,
                r.Str("rlx_name") ?? "",
                r.Str("rlx_description"),
                r.Formatted("rlx_positionnement"))).ToList();
        })!;

    public Task<IReadOnlyList<Montre>> GetMontresAsync(CancellationToken ct = default) =>
        cache.GetOrCreateAsync<IReadOnlyList<Montre>>("montres", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuree;
            // Les montres sont les produits actifs qui ont un mouvement renseigné
            // (exclut les prestations comme la révision).
            var rows = await dv.GetListAsync(
                "products?$select=productid,name,productnumber,price,description,_rlx_collectionid_value," +
                "rlx_mouvement,rlx_materiau,rlx_diametre,rlx_etancheite,rlx_reservemarche" +
                "&$filter=statecode eq 0 and rlx_mouvement ne null&$orderby=price desc", ct);
            return rows.Select(ToMontre).ToList();
        })!;

    private static Montre ToMontre(JsonElement r) => new(
        r.Id("productid")!.Value,
        r.Str("name") ?? "",
        r.Str("productnumber") ?? "",
        r.Dec("price"),
        r.Formatted("price"),
        r.Str("description"),
        r.Id("_rlx_collectionid_value"),
        r.Formatted("_rlx_collectionid_value"),
        r.Str("rlx_mouvement"),
        r.Str("rlx_materiau"),
        r.Int("rlx_diametre"),
        r.Int("rlx_etancheite"),
        r.Int("rlx_reservemarche"));

    public Task<IReadOnlyList<Boutique>> GetBoutiquesAsync(CancellationToken ct = default) =>
        cache.GetOrCreateAsync<IReadOnlyList<Boutique>>("boutiques", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuree;
            var rows = await dv.GetListAsync(
                "sites?$select=siteid,name,address1_line1,address1_city,address1_telephone1,emailaddress&$orderby=name", ct);
            return rows.Select(r => new Boutique(
                r.Id("siteid")!.Value,
                r.Str("name") ?? "",
                r.Str("address1_line1"),
                r.Str("address1_city"),
                r.Str("address1_telephone1"),
                r.Str("emailaddress"))).ToList();
        })!;

    public async Task CreerDemandeDevisAsync(DemandeDevisForm f, CancellationToken ct = default)
    {
        var montres = await GetMontresAsync(ct);
        var montre = montres.FirstOrDefault(m => m.Id == f.MontreId);

        await dv.CreateAsync("leads", new Dictionary<string, object?>
        {
            ["subject"] = $"Demande de devis web - {montre?.Nom ?? "montre ROLIX"}",
            ["firstname"] = f.Prenom,
            ["lastname"] = f.Nom,
            ["emailaddress1"] = f.Email,
            ["telephone1"] = f.Telephone,
            ["description"] = f.Message,
            ["leadsourcecode"] = Choix.SourceProspectWeb,
            ["rlx_ProduitSouhaite@odata.bind"] = f.MontreId is null ? null : $"/products({f.MontreId})",
        }, "leadid", ct);
    }

    public async Task<string> CreerDemandeSavAsync(DemandeSavForm f, CancellationToken ct = default)
    {
        var contactId = await TrouverOuCreerContactAsync(f, ct);
        var montres = await GetMontresAsync(ct);
        var montre = montres.FirstOrDefault(m => m.Id == f.MontreId);
        var type = f.TypeDemande switch
        {
            Choix.TypeReparation => "Réparation",
            Choix.TypeRevision => "Révision",
            _ => "Garantie",
        };

        var created = await dv.CreateAsync("incidents", new Dictionary<string, object?>
        {
            ["title"] = $"{type} - {montre?.Nom ?? "montre"} ({f.NumeroSerie})",
            ["customerid_contact@odata.bind"] = $"/contacts({contactId})",
            ["rlx_typedemande"] = f.TypeDemande,
            ["caseorigincode"] = Choix.OrigineIncidentWeb,
            ["rlx_priseencharge"] = Choix.PriseEnChargeAValider,
            ["productid@odata.bind"] = f.MontreId is null ? null : $"/products({f.MontreId})",
            ["rlx_numeroserie"] = f.NumeroSerie,
            ["rlx_dateachat"] = f.DateAchat?.ToString("yyyy-MM-dd"),
            ["rlx_BoutiqueId@odata.bind"] = f.BoutiqueId is null ? null : $"/sites({f.BoutiqueId})",
            ["description"] = f.Description,
        }, "incidentid,ticketnumber", ct);

        return created.Str("ticketnumber") ?? "";
    }

    private async Task<Guid> TrouverOuCreerContactAsync(DemandeSavForm f, CancellationToken ct)
    {
        var existing = await dv.GetListAsync(
            $"contacts?$select=contactid&$filter=emailaddress1 eq {DataverseClient.Quote(f.Email.Trim())} and statecode eq 0&$top=1", ct);
        if (existing.Count > 0) return existing[0].Id("contactid")!.Value;

        var created = await dv.CreateAsync("contacts", new Dictionary<string, object?>
        {
            ["firstname"] = f.Prenom,
            ["lastname"] = f.Nom,
            ["emailaddress1"] = f.Email.Trim(),
            ["telephone1"] = f.Telephone,
        }, "contactid", ct);
        return created.Id("contactid")!.Value;
    }

    public async Task<SuiviResultat?> GetSuiviAsync(string numero, string email, CancellationToken ct = default)
    {
        var rows = await dv.GetListAsync(
            "incidents?$select=ticketnumber,title,statecode,rlx_etapereparation,rlx_priseencharge,createdon,_productid_value" +
            $"&$filter=ticketnumber eq {DataverseClient.Quote(numero.Trim().ToUpperInvariant())}" +
            "&$expand=customerid_contact($select=emailaddress1)&$top=1", ct);
        if (rows.Count == 0) return null;

        var r = rows[0];
        var emailClient = r.TryGetProperty("customerid_contact", out var c) && c.ValueKind == JsonValueKind.Object
            ? c.Str("emailaddress1") : null;
        // On ne révèle rien si l'e-mail ne correspond pas.
        if (!string.Equals(emailClient?.Trim(), email.Trim(), StringComparison.OrdinalIgnoreCase)) return null;

        return new SuiviResultat(
            r.Str("ticketnumber") ?? numero,
            r.Str("title") ?? "",
            r.Formatted("_productid_value"),
            DateTime.TryParse(r.Str("createdon"), out var d) ? d : DateTime.Today,
            r.Int("statecode") is int s && s != 0,
            r.Int("rlx_priseencharge"),
            r.Int("rlx_etapereparation"));
    }
}

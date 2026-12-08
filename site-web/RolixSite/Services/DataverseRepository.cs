using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using RolixSite.Options;
using RolixSite.Models;

namespace RolixSite.Services;

/// <summary>Accès aux données ROLIX dans Dataverse (tables product, rlx_collection, site, lead, contact, incident).</summary>
public class DataverseRepository(DataverseClient dv, IMemoryCache cache, IOptions<DataverseOptions> options) : IRolixRepository
{
    /// <summary>En développement (CacheSecondes = 0) chaque rechargement de page relit le CRM.</summary>
    private TimeSpan CacheDuree => TimeSpan.FromSeconds(Math.Max(options.Value.CacheSecondes, 0.001));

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
                "rlx_mouvement,rlx_materiau,rlx_diametre,rlx_etancheite,rlx_reservemarche,rlx_photo_timestamp," +
                "rlx_calibre,rlx_typemouvement,rlx_frequence,rlx_rubis,rlx_fonctions,rlx_epaisseur,rlx_verre," +
                "rlx_fondboitier,rlx_bracelet,rlx_fermoir,createdon" +
                "&$filter=statecode eq 0 and rlx_mouvement ne null&$orderby=price desc", ct);
            return rows.Select(ToMontre).ToList();
        })!;

    private static Montre ToMontre(JsonElement r) => new(
        r.Id("productid")!.Value,
        r.Str("name") ?? "",
        r.Str("productnumber") ?? "",
        r.Dec("price"),
        Prix.Affiche(r.Dec("price")),
        r.Str("description"),
        r.Id("_rlx_collectionid_value"),
        r.Formatted("_rlx_collectionid_value"),
        r.Str("rlx_mouvement"),
        r.Str("rlx_materiau"),
        r.Int("rlx_diametre"),
        r.Int("rlx_etancheite"),
        r.Int("rlx_reservemarche"))
    {
        // L'horodatage change à chaque nouvelle photo : il sert de version dans l'adresse de l'image.
        PhotoVersion = r.TryGetProperty("rlx_photo_timestamp", out var t) && t.ValueKind == JsonValueKind.Number
            ? t.GetRawText() : null,
        Calibre = r.Str("rlx_calibre"),
        TypeMouvement = r.Str("rlx_typemouvement"),
        Frequence = r.Int("rlx_frequence"),
        Rubis = r.Int("rlx_rubis"),
        Fonctions = r.Str("rlx_fonctions"),
        Epaisseur = r.Dec("rlx_epaisseur"),
        Verre = r.Str("rlx_verre"),
        FondBoitier = r.Str("rlx_fondboitier"),
        Bracelet = r.Str("rlx_bracelet"),
        Fermoir = r.Str("rlx_fermoir"),
        AjouteeLe = DateTime.TryParse(r.Str("createdon"), out var cree) ? cree : null,
    };

    public Task<byte[]?> GetPhotoAsync(Guid montreId, CancellationToken ct = default) =>
        dv.GetBytesAsync($"products({montreId})/rlx_photo/$value?size=full", ct);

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

    public async Task CreerContactAsync(ContactForm f, Guid? contactId, CancellationToken ct = default)
    {
        await dv.CreateAsync("leads", new Dictionary<string, object?>
        {
            ["subject"] = $"Contact web - {f.Sujet}",
            ["firstname"] = f.Prenom,
            ["lastname"] = f.Nom,
            ["emailaddress1"] = f.Email,
            ["telephone1"] = f.Telephone,
            ["description"] = f.Message,
            ["leadsourcecode"] = Choix.SourceProspectWeb,
            ["parentcontactid@odata.bind"] = contactId is null ? null : $"/contacts({contactId})",
        }, "leadid", ct);
    }

    public async Task CreerDemandeDevisAsync(DemandeDevisForm f, Guid contactId, CancellationToken ct = default)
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
            ["parentcontactid@odata.bind"] = $"/contacts({contactId})",
            ["rlx_ProduitSouhaite@odata.bind"] = f.MontreId is null ? null : $"/products({f.MontreId})",
        }, "leadid", ct);

        // US-02 (revue du Sprint 1) : la demande doit apparaître comme un devis dans le CRM.
        // Devis en brouillon pour le client, avec la montre au prix de la liste de prix : le commercial le complète puis l'active.
        if (montre is null) return;
        var produit = (await dv.GetListAsync(
            $"products?$select=_pricelevelid_value,_defaultuomid_value&$filter=productid eq {montre.Id}", ct)).FirstOrDefault();
        var listePrix = produit.ValueKind == JsonValueKind.Object ? produit.Id("_pricelevelid_value") : null;
        var unite = produit.ValueKind == JsonValueKind.Object ? produit.Id("_defaultuomid_value") : null;
        if (listePrix is null || unite is null) return;

        var devis = await dv.CreateAsync("quotes", new Dictionary<string, object?>
        {
            ["name"] = $"Demande de devis web - {montre.Nom}",
            ["customerid_contact@odata.bind"] = $"/contacts({contactId})",
            ["pricelevelid@odata.bind"] = $"/pricelevels({listePrix})",
            ["description"] = string.Join("\n", new[]
            {
                "Demande faite sur le site ROLIX.",
                string.IsNullOrWhiteSpace(f.Telephone) ? null : $"Téléphone : {f.Telephone}",
                string.IsNullOrWhiteSpace(f.Message) ? null : $"Message du client : {f.Message}",
            }.Where(l => l is not null)),
        }, "quoteid", ct);
        await dv.CreateAsync("quotedetails", new Dictionary<string, object?>
        {
            ["quoteid@odata.bind"] = $"/quotes({devis.Id("quoteid")})",
            ["productid@odata.bind"] = $"/products({montre.Id})",
            ["uomid@odata.bind"] = $"/uoms({unite})",
            ["quantity"] = 1,
            ["ispriceoverridden"] = false,
        }, "quotedetailid", ct);
    }

    public async Task<string> CreerDemandeSavAsync(DemandeSavForm f, Guid contactId, CancellationToken ct = default)
    {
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

    private const string ColonnesSuivi =
        "ticketnumber,title,statecode,rlx_etapereparation,rlx_priseencharge,createdon,_productid_value";

    private static SuiviResultat ToSuivi(JsonElement r) => new(
        r.Str("ticketnumber") ?? "",
        r.Str("title") ?? "",
        r.Formatted("_productid_value"),
        Date(r),
        r.Int("statecode") is int s && s != 0,
        r.Int("rlx_priseencharge"),
        r.Int("rlx_etapereparation"));

    private static DateTime Date(JsonElement r) =>
        DateTime.TryParse(r.Str("createdon"), out var d) ? d.ToLocalTime() : DateTime.Today;

    public async Task<SuiviResultat?> GetSuiviAsync(string numero, Guid contactId, CancellationToken ct = default)
    {
        var rows = await dv.GetListAsync(
            $"incidents?$select={ColonnesSuivi}" +
            $"&$filter=ticketnumber eq {DataverseClient.Quote(numero.Trim().ToUpperInvariant())} and _customerid_value eq {contactId}&$top=1", ct);
        return rows.Count == 0 ? null : ToSuivi(rows[0]);
    }

    // ---- Comptes clients ----

    private const string ColonnesContact = "contactid,firstname,lastname,emailaddress1,telephone1,rlx_motdepassesite";

    private static ClientCompte ToClient(JsonElement r) => new(
        r.Id("contactid")!.Value, r.Str("firstname") ?? "", r.Str("lastname") ?? "",
        r.Str("emailaddress1") ?? "", r.Str("telephone1"), r.Str("rlx_motdepassesite"));

    public async Task<ClientCompte?> TrouverClientAsync(string email, CancellationToken ct = default)
    {
        // Priorité à la fiche qui a déjà un compte, si l'e-mail est en double dans le CRM.
        var rows = await dv.GetListAsync(
            $"contacts?$select={ColonnesContact}&$filter=emailaddress1 eq {DataverseClient.Quote(email.Trim())} and statecode eq 0" +
            "&$orderby=rlx_comptesiteweb desc,createdon asc&$top=1", ct);
        return rows.Count == 0 ? null : ToClient(rows[0]);
    }

    public async Task<ClientCompte?> GetClientAsync(Guid contactId, CancellationToken ct = default)
    {
        var rows = await dv.GetListAsync($"contacts?$select={ColonnesContact}&$filter=contactid eq {contactId} and statecode eq 0", ct);
        return rows.Count == 0 ? null : ToClient(rows[0]);
    }

    public async Task<ClientCompte> CreerCompteAsync(InscriptionForm f, string empreinte, CancellationToken ct = default)
    {
        var existant = await TrouverClientAsync(f.Email, ct);
        if (existant?.EmpreinteMotDePasse is not null) throw new CompteExistantException();

        if (existant is not null)
        {
            // Le client est déjà connu du CRM (achat en boutique, demande SAV…) : on relie le compte à sa fiche.
            await dv.UpdateAsync("contacts", existant.ContactId, new Dictionary<string, object?>
            {
                ["rlx_motdepassesite"] = empreinte,
                ["rlx_comptesiteweb"] = true,
                ["telephone1"] = existant.Telephone ?? f.Telephone,
            }, ct);
            return existant with { EmpreinteMotDePasse = empreinte, Telephone = existant.Telephone ?? f.Telephone };
        }

        var created = await dv.CreateAsync("contacts", new Dictionary<string, object?>
        {
            ["firstname"] = f.Prenom.Trim(),
            ["lastname"] = f.Nom.Trim(),
            ["emailaddress1"] = f.Email.Trim(),
            ["telephone1"] = f.Telephone,
            ["rlx_motdepassesite"] = empreinte,
            ["rlx_comptesiteweb"] = true,
        }, ColonnesContact, ct);
        return ToClient(created);
    }

    public Task EnregistrerConnexionAsync(Guid contactId, CancellationToken ct = default) =>
        dv.UpdateAsync("contacts", contactId, new Dictionary<string, object?>
        {
            ["rlx_derniereconnexionsite"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
        }, ct);

    public async Task<EspaceClient> GetEspaceClientAsync(Guid contactId, CancellationToken ct = default)
    {
        var client = await GetClientAsync(contactId, ct) ?? throw new DataverseException("Fiche contact introuvable.");
        var parClient = $"_customerid_value eq {contactId}";

        var sav = dv.GetListAsync($"incidents?$select={ColonnesSuivi}&$filter={parClient}&$orderby=createdon desc", ct);
        var leads = dv.GetListAsync(
            $"leads?$select=subject,statuscode,createdon,_rlx_produitsouhaite_value&$filter=_parentcontactid_value eq {contactId}&$orderby=createdon desc", ct);
        var devis = dv.GetListAsync(
            $"quotes?$select=quotenumber,name,statuscode,totalamount,createdon&$filter={parClient}&$orderby=createdon desc", ct);
        var commandes = dv.GetListAsync(
            $"salesorders?$select=ordernumber,name,statuscode,totalamount,createdon&$filter={parClient}&$orderby=createdon desc", ct);
        var factures = dv.GetListAsync(
            $"invoices?$select=invoicenumber,name,statuscode,totalamount,createdon&$filter={parClient}&$orderby=createdon desc", ct);
        await Task.WhenAll(sav, leads, devis, commandes, factures);

        static List<DocumentClient> Docs(List<JsonElement> rows, string colNumero) => rows.Select(r => new DocumentClient(
            r.Str(colNumero) ?? "", r.Str("name") ?? "", r.Formatted("statuscode"), Prix.Affiche(r.Dec("totalamount")), Date(r))).ToList();

        return new EspaceClient(
            client,
            sav.Result.Select(ToSuivi).ToList(),
            leads.Result.Select(r => new DemandeDevisClient(r.Str("subject") ?? "", r.Formatted("_rlx_produitsouhaite_value"),
                r.Formatted("statuscode"), Date(r))).ToList(),
            Docs(devis.Result, "quotenumber"),
            Docs(commandes.Result, "ordernumber"),
            Docs(factures.Result, "invoicenumber"));
    }
}

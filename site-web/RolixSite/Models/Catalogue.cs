namespace RolixSite.Models;

public record Collection(Guid Id, string Nom, string? Description, string? Positionnement);

public record Montre(
    Guid Id,
    string Nom,
    string Reference,
    decimal? Prix,
    string? PrixAffiche,
    string? Description,
    Guid? CollectionId,
    string? CollectionNom,
    string? Mouvement,
    string? Materiau,
    int? Diametre,
    int? Etancheite,
    int? ReserveMarche)
{
    /// <summary>Version de la photo (horodatage du CRM) ; null si la montre n'a pas de photo.</summary>
    public string? PhotoVersion { get; init; }

    public bool APhoto => PhotoVersion is not null;

    // Fiche technique, organisée comme celles des horlogers (mouvement, boîtier, bracelet).
    public string? Calibre { get; init; }
    public string? TypeMouvement { get; init; }
    public int? Frequence { get; init; }
    public int? Rubis { get; init; }
    public string? Fonctions { get; init; }
    public decimal? Epaisseur { get; init; }
    public string? Verre { get; init; }
    public string? FondBoitier { get; init; }
    public string? Bracelet { get; init; }
    public string? Fermoir { get; init; }

    /// <summary>Date d'ajout au catalogue : les plus récentes sont les nouveautés.</summary>
    public DateTime? AjouteeLe { get; init; }
}

/// <summary>Paramètres du partiel _VisuelMontre (photo ou cadran).</summary>
/// <summary>Prix affiché aux clients : « 42 000 CHF » (pas de centimes, séparateur de milliers suisse).</summary>
public static class Prix
{
    private static readonly System.Globalization.CultureInfo Ch = System.Globalization.CultureInfo.GetCultureInfo("fr-CH");
    public static string? Affiche(decimal? montant) => montant is decimal m ? m.ToString("#,##0", Ch) + " CHF" : null;
}

public record VisuelMontre(Montre Montre, string Id, bool Vivant, string Taille);

public record Boutique(Guid Id, string Nom, string? Adresse, string? Ville, string? Telephone, string? Email);

/// <summary>Valeurs des choix Dataverse (colonnes rlx_*), identiques à celles du CRM.</summary>
public static class Choix
{
    public const int SourceProspectWeb = 8;     // lead.leadsourcecode = Web
    public const int OrigineIncidentWeb = 3;    // incident.caseorigincode = Web

    public const int TypePlainte = 721000000;
    public const int TypeReparation = 721000001;
    public const int TypeRevision = 721000002;
    public const int TypeGarantie = 721000003;

    public const int PriseEnChargeAValider = 721000000;
    public const int PriseEnChargeAcceptee = 721000001;
    public const int PriseEnChargeRefusee = 721000002;

    /// <summary>rlx_etapereparation, dans l'ordre du flux SAV de la présentation SAE (diapo 8).</summary>
    public static readonly (int Valeur, string Libelle)[] Etapes =
    {
        (721000000, "Réception de la demande"),
        (721000001, "Diagnostic"),
        (721000002, "Devis à valider (hors garantie)"),
        (721000003, "En réparation"),
        (721000004, "Réparation terminée"),
    };
}

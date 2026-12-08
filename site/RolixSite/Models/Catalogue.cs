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
    int? ReserveMarche);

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

    /// <summary>rlx_etapereparation, dans l'ordre du parcours atelier.</summary>
    public static readonly (int Valeur, string Libelle)[] Etapes =
    {
        (721000000, "Réception"),
        (721000001, "Diagnostic"),
        (721000002, "En attente de pièces"),
        (721000003, "En réparation"),
        (721000004, "Contrôle qualité"),
        (721000005, "Prête à restituer"),
        (721000006, "Restituée"),
    };
}

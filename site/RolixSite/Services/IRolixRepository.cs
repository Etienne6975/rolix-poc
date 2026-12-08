using RolixSite.Models;

namespace RolixSite.Services;

public interface IRolixRepository
{
    /// <summary>true si les données viennent du Dataverse, false en mode démonstration.</summary>
    bool EstConnecte { get; }

    Task<IReadOnlyList<Collection>> GetCollectionsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Montre>> GetMontresAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Boutique>> GetBoutiquesAsync(CancellationToken ct = default);

    /// <summary>US-02 : crée un prospect (origine Web) avec la montre souhaitée.</summary>
    Task CreerDemandeDevisAsync(DemandeDevisForm form, CancellationToken ct = default);

    /// <summary>US-07 : retrouve ou crée le contact puis crée la demande SAV "À valider". Renvoie le n° de demande.</summary>
    Task<string> CreerDemandeSavAsync(DemandeSavForm form, CancellationToken ct = default);

    /// <summary>Suivi d'une demande : n° + e-mail du client doivent correspondre.</summary>
    Task<SuiviResultat?> GetSuiviAsync(string numero, string email, CancellationToken ct = default);
}

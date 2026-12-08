using RolixSite.Models;

namespace RolixSite.Services;

public interface IRolixRepository
{
    /// <summary>true si les données viennent du Dataverse, false en mode démonstration.</summary>
    bool EstConnecte { get; }

    Task<IReadOnlyList<Collection>> GetCollectionsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Montre>> GetMontresAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Boutique>> GetBoutiquesAsync(CancellationToken ct = default);

    /// <summary>Photo de la montre (colonne image rlx_photo du produit), null si aucune.</summary>
    Task<byte[]?> GetPhotoAsync(Guid montreId, CancellationToken ct = default);

    /// <summary>US-02 : crée un prospect (origine Web) relié au contact du client connecté.</summary>
    Task CreerDemandeDevisAsync(DemandeDevisForm form, Guid contactId, CancellationToken ct = default);

    /// <summary>US-03 : message du formulaire de contact, enregistré comme prospect dans le CRM.</summary>
    Task CreerContactAsync(ContactForm form, Guid? contactId, CancellationToken ct = default);

    /// <summary>US-07 : crée la demande SAV "À valider" pour le contact du client connecté. Renvoie le n° de demande.</summary>
    Task<string> CreerDemandeSavAsync(DemandeSavForm form, Guid contactId, CancellationToken ct = default);

    /// <summary>Suivi d'une demande : elle doit appartenir au contact connecté.</summary>
    Task<SuiviResultat?> GetSuiviAsync(string numero, Guid contactId, CancellationToken ct = default);

    // Comptes clients : un compte = une fiche contact du CRM.
    Task<ClientCompte?> TrouverClientAsync(string email, CancellationToken ct = default);
    Task<ClientCompte?> GetClientAsync(Guid contactId, CancellationToken ct = default);

    /// <summary>Crée le compte : relie la fiche contact existante (même e-mail, sans compte) ou en crée une.</summary>
    Task<ClientCompte> CreerCompteAsync(InscriptionForm form, string empreinte, CancellationToken ct = default);

    Task EnregistrerConnexionAsync(Guid contactId, CancellationToken ct = default);

    /// <summary>Tout ce qui est relié au contact : demandes SAV, demandes de devis, devis, commandes, factures.</summary>
    Task<EspaceClient> GetEspaceClientAsync(Guid contactId, CancellationToken ct = default);
}

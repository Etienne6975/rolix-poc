namespace RolixSite.Options;

/// <summary>
/// Connexion au Dataverse ROLIX (section "Dataverse" de appsettings.json).
/// Authentification "client credentials" : une inscription d'application Entra ID
/// + un utilisateur d'application Dataverse avec le rôle "ROLIX - Site web".
/// </summary>
public class DataverseOptions
{
    public const string Section = "Dataverse";

    /// <summary>URL de l'environnement, ex. https://butinfosaedyynamicsrolix.crm17.dynamics.com</summary>
    public string Url { get; set; } = "";
    public string TenantId { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";

    /// <summary>Force les données de démonstration même si la connexion est configurée.</summary>
    public bool DemoMode { get; set; }

    /// <summary>
    /// Développement : utilise le compte connecté dans Azure CLI (az login) au lieu
    /// d'une inscription d'application. Les données sont lues avec TES droits Dataverse.
    /// </summary>
    public bool UseAzureCli { get; set; }

    /// <summary>
    /// Développement : connexion par code (https://microsoft.com/devicelogin) avec ton compte.
    /// Ni inscription d'application, ni secret, ni Azure CLI.
    /// </summary>
    public bool UseDeviceLogin { get; set; }

    /// <summary>Durée de mise en cache du catalogue (montres, collections, boutiques). 0 = relu à chaque page.</summary>
    public int CacheSecondes { get; set; } = 300;

    public bool UsesClientSecret =>
        !string.IsNullOrWhiteSpace(TenantId) &&
        !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret);

    public bool UsesDeviceLogin => UseDeviceLogin && !UsesClientSecret && !string.IsNullOrWhiteSpace(TenantId);

    public bool IsConfigured => !string.IsNullOrWhiteSpace(Url) && (UseAzureCli || UsesClientSecret || UsesDeviceLogin);

    public string ModeAuthentification =>
        UsesClientSecret ? "inscription d'application" : UsesDeviceLogin ? "connexion par code (compte utilisateur)" : "Azure CLI (az login)";
}

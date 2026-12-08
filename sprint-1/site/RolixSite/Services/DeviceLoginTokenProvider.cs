using System.Text.Json;
using Microsoft.Extensions.Options;
using RolixSite.Options;

namespace RolixSite.Services;

/// <summary>
/// Développement : connexion "par code" (flux device code d'Entra ID) avec le client public
/// Microsoft prévu pour les exemples Dataverse. Aucune inscription d'application ni secret :
/// au démarrage la console affiche un code à saisir sur https://microsoft.com/devicelogin,
/// puis le site lit et écrit dans Dataverse avec les droits du compte connecté.
/// </summary>
public class DeviceLoginTokenProvider(IHttpClientFactory httpFactory, IOptions<DataverseOptions> options,
    ILogger<DeviceLoginTokenProvider> logger) : BackgroundService
{
    /// <summary>Client public des exemples Dataverse (documenté par Microsoft pour le développement).</summary>
    private const string ClientId = "51f81489-12ee-4a9e-aaae-a2591f45987d";

    private readonly DataverseOptions _o = options.Value;
    private readonly TaskCompletionSource _connecte = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly SemaphoreSlim _lock = new(1, 1);
    private string? _accessToken;
    private string? _refreshToken;
    private DateTimeOffset _expiry;

    /// <summary>Message à afficher tant que la connexion n'est pas faite (code + adresse).</summary>
    public string? MessageConnexion { get; private set; }
    public string? Erreur { get; private set; }
    public bool EstConnecte => _connecte.Task.IsCompletedSuccessfully;

    private string Authority => $"https://login.microsoftonline.com/{_o.TenantId}/oauth2/v2.0";
    private string Scope => $"{_o.Url.TrimEnd('/')}/user_impersonation offline_access";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var http = httpFactory.CreateClient();
            using var resp = await http.PostAsync($"{Authority}/devicecode", new FormUrlEncodedContent(
                new Dictionary<string, string> { ["client_id"] = ClientId, ["scope"] = Scope }), stoppingToken);
            var body = await resp.Content.ReadAsStringAsync(stoppingToken);
            if (!resp.IsSuccessStatusCode) throw new DataverseException("Demande de code refusée : " + body);

            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            var deviceCode = root.GetProperty("device_code").GetString()!;
            var userCode = root.GetProperty("user_code").GetString()!;
            var url = root.GetProperty("verification_uri").GetString()!;
            var interval = root.TryGetProperty("interval", out var i) ? i.GetInt32() : 5;
            var expiresAt = DateTimeOffset.UtcNow.AddSeconds(root.GetProperty("expires_in").GetInt32());

            MessageConnexion = $"Connexion au CRM ROLIX : ouvrez {url} et saisissez le code {userCode}";
            logger.LogWarning("\n\n=================================================================\n  {Message}\n=================================================================\n", MessageConnexion);

            while (!stoppingToken.IsCancellationRequested && DateTimeOffset.UtcNow < expiresAt)
            {
                await Task.Delay(TimeSpan.FromSeconds(interval), stoppingToken);
                var (ok, erreur) = await DemanderJetonAsync(new Dictionary<string, string>
                {
                    ["grant_type"] = "urn:ietf:params:oauth:grant-type:device_code",
                    ["client_id"] = ClientId,
                    ["device_code"] = deviceCode,
                }, stoppingToken);
                if (ok)
                {
                    MessageConnexion = null;
                    logger.LogWarning("ROLIX : connecté au CRM, le site lit maintenant les données Dataverse.");
                    _connecte.TrySetResult();
                    return;
                }
                if (erreur == "slow_down") interval += 5;
                else if (erreur != "authorization_pending") throw new DataverseException("Connexion refusée : " + erreur);
            }
            throw new DataverseException("Le code a expiré : relancez le site pour en obtenir un nouveau.");
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            Erreur = ex.Message;
            logger.LogError("ROLIX : {Erreur}", ex.Message);
            _connecte.TrySetException(ex);
        }
    }

    private async Task<(bool Ok, string? Erreur)> DemanderJetonAsync(Dictionary<string, string> form, CancellationToken ct)
    {
        var http = httpFactory.CreateClient();
        form["scope"] = Scope;
        using var resp = await http.PostAsync($"{Authority}/token", new FormUrlEncodedContent(form), ct);
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        var root = doc.RootElement;
        if (!resp.IsSuccessStatusCode)
            return (false, root.TryGetProperty("error", out var e) ? e.GetString() : "erreur inconnue");

        _accessToken = root.GetProperty("access_token").GetString();
        if (root.TryGetProperty("refresh_token", out var r)) _refreshToken = r.GetString();
        _expiry = DateTimeOffset.UtcNow.AddSeconds(root.GetProperty("expires_in").GetInt32() - 120);
        return (true, null);
    }

    /// <summary>Jeton valide ; attend la connexion (au plus 2 minutes) si elle n'est pas encore faite.</summary>
    public async Task<string> GetTokenAsync(CancellationToken ct)
    {
        var attente = await Task.WhenAny(_connecte.Task, Task.Delay(TimeSpan.FromMinutes(2), ct));
        if (attente != _connecte.Task)
            throw new DataverseException(MessageConnexion ?? Erreur ?? "Connexion au CRM en attente.");
        await _connecte.Task; // relance l'erreur éventuelle

        if (DateTimeOffset.UtcNow < _expiry) return _accessToken!;
        await _lock.WaitAsync(ct);
        try
        {
            if (DateTimeOffset.UtcNow < _expiry) return _accessToken!;
            var (ok, erreur) = await DemanderJetonAsync(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = ClientId,
                ["refresh_token"] = _refreshToken ?? "",
            }, ct);
            if (!ok) throw new DataverseException("Renouvellement de la connexion impossible (" + erreur + ") : relancez le site.");
            return _accessToken!;
        }
        finally { _lock.Release(); }
    }
}

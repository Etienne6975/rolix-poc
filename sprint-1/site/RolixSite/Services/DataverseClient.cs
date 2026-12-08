using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RolixSite.Options;

namespace RolixSite.Services;

/// <summary>
/// Client minimal de l'API Web Dataverse (OData v4), sans dépendance externe.
/// Le jeton est obtenu par le flux "client credentials" d'Entra ID et mis en cache.
/// </summary>
public class DataverseClient
{
    public const string FormattedSuffix = "@OData.Community.Display.V1.FormattedValue";

    private readonly HttpClient _http;
    private readonly DataverseOptions _options;
    private readonly ILogger<DataverseClient> _logger;
    private static readonly SemaphoreSlim TokenLock = new(1, 1);
    private static string? _token;
    private static DateTimeOffset _tokenExpiry;

    private readonly DeviceLoginTokenProvider? _deviceLogin;

    public DataverseClient(HttpClient http, IOptions<DataverseOptions> options, ILogger<DataverseClient> logger,
        IServiceProvider services)
    {
        _deviceLogin = services.GetService<DeviceLoginTokenProvider>();
        _http = http;
        _options = options.Value;
        _logger = logger;
        _http.BaseAddress = new Uri(_options.Url.TrimEnd('/') + "/api/data/v9.2/");
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _http.DefaultRequestHeaders.Add("OData-Version", "4.0");
        _http.DefaultRequestHeaders.Add("OData-MaxVersion", "4.0");
    }

    private async Task<string> GetTokenAsync(CancellationToken ct)
    {
        if (_options.UsesDeviceLogin && _deviceLogin is not null) return await _deviceLogin.GetTokenAsync(ct);

        if (_token is not null && DateTimeOffset.UtcNow < _tokenExpiry) return _token;
        await TokenLock.WaitAsync(ct);
        try
        {
            if (_token is not null && DateTimeOffset.UtcNow < _tokenExpiry) return _token;

            if (!_options.UsesClientSecret && _options.UseAzureCli)
            {
                _token = await AzureCliTokenAsync(ct);
                _tokenExpiry = DateTimeOffset.UtcNow.AddMinutes(45);
                return _token;
            }

            var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = _options.ClientId,
                ["client_secret"] = _options.ClientSecret,
                ["grant_type"] = "client_credentials",
                ["scope"] = _options.Url.TrimEnd('/') + "/.default",
            });
            using var resp = await _http.PostAsync(
                $"https://login.microsoftonline.com/{_options.TenantId}/oauth2/v2.0/token", form, ct);
            var body = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode)
                throw new DataverseException($"Échec d'authentification Entra ID ({(int)resp.StatusCode}) : {body}");

            using var doc = JsonDocument.Parse(body);
            _token = doc.RootElement.GetProperty("access_token").GetString();
            var expiresIn = doc.RootElement.GetProperty("expires_in").GetInt32();
            _tokenExpiry = DateTimeOffset.UtcNow.AddSeconds(expiresIn - 120);
            return _token!;
        }
        finally
        {
            TokenLock.Release();
        }
    }

    /// <summary>Jeton du compte connecté dans Azure CLI : az account get-access-token.</summary>
    private async Task<string> AzureCliTokenAsync(CancellationToken ct)
    {
        var args = $"account get-access-token --resource {_options.Url.TrimEnd('/')} --query accessToken -o tsv";
        var windows = OperatingSystem.IsWindows();
        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = windows ? "cmd.exe" : "az",
            Arguments = windows ? $"/c az {args}" : args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        using var p = System.Diagnostics.Process.Start(psi)
            ?? throw new DataverseException("Impossible de lancer Azure CLI (az).");
        var output = await p.StandardOutput.ReadToEndAsync(ct);
        var error = await p.StandardError.ReadToEndAsync(ct);
        await p.WaitForExitAsync(ct);
        if (p.ExitCode != 0 || string.IsNullOrWhiteSpace(output))
            throw new DataverseException("Azure CLI n'a pas fourni de jeton. Lancez 'az login' puis relancez le site. Détail : " + error.Trim());
        return output.Trim();
    }

    private async Task<HttpRequestMessage> BuildAsync(HttpMethod method, string path, CancellationToken ct)
    {
        var req = new HttpRequestMessage(method, path);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await GetTokenAsync(ct));
        req.Headers.Add("Prefer", "odata.include-annotations=\"OData.Community.Display.V1.FormattedValue\"");
        return req;
    }

    /// <summary>GET d'une collection : renvoie les éléments de "value".</summary>
    public async Task<List<JsonElement>> GetListAsync(string path, CancellationToken ct = default)
    {
        using var req = await BuildAsync(HttpMethod.Get, path, ct);
        using var resp = await _http.SendAsync(req, ct);
        var body = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode) throw Error("GET", path, resp, body);
        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("value").EnumerateArray().Select(e => e.Clone()).ToList();
    }

    /// <summary>POST d'une ligne : renvoie la ligne créée avec les colonnes demandées.</summary>
    public async Task<JsonElement> CreateAsync(string entitySet, Dictionary<string, object?> data, string select, CancellationToken ct = default)
    {
        using var req = await BuildAsync(HttpMethod.Post, $"{entitySet}?$select={select}", ct);
        req.Headers.Remove("Prefer");
        req.Headers.Add("Prefer", "return=representation");
        var json = JsonSerializer.Serialize(data.Where(kv => kv.Value is not null).ToDictionary(kv => kv.Key, kv => kv.Value));
        req.Content = new StringContent(json, Encoding.UTF8, "application/json");
        using var resp = await _http.SendAsync(req, ct);
        var body = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode) throw Error("POST", entitySet, resp, body);
        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.Clone();
    }

    /// <summary>GET d'un contenu binaire (fichier, image) ; null s'il est vide ou absent.</summary>
    public async Task<byte[]?> GetBytesAsync(string path, CancellationToken ct = default)
    {
        using var req = await BuildAsync(HttpMethod.Get, path, ct);
        using var resp = await _http.SendAsync(req, ct);
        if (resp.StatusCode is System.Net.HttpStatusCode.NotFound or System.Net.HttpStatusCode.NoContent) return null;
        if (!resp.IsSuccessStatusCode) throw Error("GET", path, resp, await resp.Content.ReadAsStringAsync(ct));
        var bytes = await resp.Content.ReadAsByteArrayAsync(ct);
        return bytes.Length == 0 ? null : bytes;
    }

    /// <summary>PATCH d'une ligne existante.</summary>
    public async Task UpdateAsync(string entitySet, Guid id, Dictionary<string, object?> data, CancellationToken ct = default)
    {
        using var req = await BuildAsync(HttpMethod.Patch, $"{entitySet}({id})", ct);
        req.Headers.Add("If-Match", "*");
        req.Content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
        using var resp = await _http.SendAsync(req, ct);
        var body = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode) throw Error("PATCH", entitySet, resp, body);
    }

    private DataverseException Error(string verb, string path, HttpResponseMessage resp, string body)
    {
        _logger.LogError("Dataverse {Verb} {Path} -> {Status} {Body}", verb, path, (int)resp.StatusCode, body);
        return new DataverseException($"Dataverse a répondu {(int)resp.StatusCode} sur {verb} {path}");
    }

    /// <summary>Échappe une valeur texte pour un filtre OData ('O''Brien').</summary>
    public static string Quote(string value) => "'" + value.Replace("'", "''") + "'";
}

public class DataverseException(string message) : Exception(message);

/// <summary>Lecture tolérante des propriétés JSON renvoyées par Dataverse.</summary>
public static class JsonExtensions
{
    public static string? Str(this JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    public static string? Formatted(this JsonElement e, string name) => e.Str(name + DataverseClient.FormattedSuffix);

    public static int? Int(this JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : null;

    public static decimal? Dec(this JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDecimal() : null;

    public static Guid? Id(this JsonElement e, string name) =>
        Guid.TryParse(e.Str(name), out var g) ? g : null;
}

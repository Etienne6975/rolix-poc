using System.Security.Cryptography;

namespace RolixSite.Services;

/// <summary>
/// Empreinte des mots de passe (PBKDF2-SHA256, 100 000 itérations, sel aléatoire).
/// Seule l'empreinte est enregistrée dans le CRM (contact.rlx_motdepassesite), jamais le mot de passe.
/// </summary>
public static class MotDePasse
{
    private const int Iterations = 100_000;

    public static string Empreinte(string motDePasse)
    {
        var sel = RandomNumberGenerator.GetBytes(16);
        var cle = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256${Iterations}${Convert.ToBase64String(sel)}${Convert.ToBase64String(cle)}";
    }

    public static bool Verifier(string motDePasse, string? empreinte)
    {
        var p = empreinte?.Split('$');
        if (p is not { Length: 4 } || p[0] != "pbkdf2-sha256" || !int.TryParse(p[1], out var it)) return false;
        var sel = Convert.FromBase64String(p[2]);
        var attendu = Convert.FromBase64String(p[3]);
        var cle = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, it, HashAlgorithmName.SHA256, attendu.Length);
        return CryptographicOperations.FixedTimeEquals(cle, attendu);
    }
}

using System.Security.Claims;
using RolixSite.Models;

namespace RolixSite.Services;

public static class ClientConnecte
{
    public static Guid? ContactId(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public static ClaimsPrincipal Principal(ClientCompte c) => new(new ClaimsIdentity(
    [
        new Claim(ClaimTypes.NameIdentifier, c.ContactId.ToString()),
        new Claim(ClaimTypes.Name, c.NomComplet),
        new Claim(ClaimTypes.GivenName, c.Prenom),
        new Claim(ClaimTypes.Email, c.Email),
    ], "RolixClient"));
}

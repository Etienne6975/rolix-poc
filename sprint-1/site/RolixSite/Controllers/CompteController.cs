using Microsoft.AspNetCore.Mvc;

namespace RolixSite.Controllers;

/// <summary>
/// « Mon compte » (maquette SAE, diapo 9). Sans authentification client pour l'instant
/// (question client Q-03 ouverte) : l'espace regroupe les services liés à la montre du client.
/// </summary>
public class CompteController : Controller
{
    public IActionResult Index() => View();
}

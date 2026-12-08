using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RolixSite.Models;
using RolixSite.Services;

namespace RolixSite.Controllers;

public class HomeController(IRolixRepository repo, ILogger<HomeController> logger) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        try
        {
            ViewBag.Collections = await repo.GetCollectionsAsync(ct);
            ViewBag.Montres = await repo.GetMontresAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Chargement de l'accueil");
            ViewBag.Collections = Array.Empty<Collection>();
            ViewBag.Montres = Array.Empty<Montre>();
            ViewBag.Erreur = true;
        }
        return View();
    }

    public IActionResult Introuvable() => View();

    /// <summary>Diagnostic de la connexion Dataverse : /Home/Etat</summary>
    public async Task<IActionResult> Etat(CancellationToken ct)
    {
        try
        {
            var collections = await repo.GetCollectionsAsync(ct);
            var montres = await repo.GetMontresAsync(ct);
            var boutiques = await repo.GetBoutiquesAsync(ct);
            return Json(new
            {
                source = repo.EstConnecte ? "Dataverse" : "Démonstration",
                collections = collections.Count,
                montres = montres.Count,
                boutiques = boutiques.Select(b => b.Nom),
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { source = repo.EstConnecte ? "Dataverse" : "Démonstration", erreur = ex.Message });
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}

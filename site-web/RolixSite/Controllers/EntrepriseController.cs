using Microsoft.AspNetCore.Mvc;
using RolixSite.Models;
using RolixSite.Services;

namespace RolixSite.Controllers;

/// <summary>« Notre entreprise » (maquette SAE, diapo 9) : présentation de ROLIX et de ses boutiques.</summary>
public class EntrepriseController(IRolixRepository repo, ILogger<EntrepriseController> logger) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        try { ViewBag.Boutiques = await repo.GetBoutiquesAsync(ct); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Chargement des boutiques");
            ViewBag.Boutiques = Array.Empty<Boutique>();
        }
        return View();
    }
}

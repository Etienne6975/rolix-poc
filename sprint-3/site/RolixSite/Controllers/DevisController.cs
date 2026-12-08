using Microsoft.AspNetCore.Mvc;
using RolixSite.Models;
using RolixSite.Services;

namespace RolixSite.Controllers;

/// <summary>US-02 : demande de devis en ligne (crée un prospect d'origine Web dans le CRM).</summary>
public class DevisController(IRolixRepository repo, ILogger<DevisController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(Guid? montre, CancellationToken ct)
    {
        ViewBag.Montres = await repo.GetMontresAsync(ct);
        return View(new DemandeDevisForm { MontreId = montre });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DemandeDevisForm form, CancellationToken ct)
    {
        var montres = await repo.GetMontresAsync(ct);
        ViewBag.Montres = montres;
        if (!string.IsNullOrEmpty(form.SiteWeb)) return RedirectToAction(nameof(Merci)); // robot
        if (!ModelState.IsValid) return View(form);

        try
        {
            await repo.CreerDemandeDevisAsync(form, ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Création de la demande de devis");
            ModelState.AddModelError("", "Votre demande n'a pas pu être envoyée. Réessayez dans quelques minutes ou appelez l'une de nos boutiques.");
            return View(form);
        }

        TempData["Montre"] = montres.FirstOrDefault(m => m.Id == form.MontreId)?.Nom;
        TempData["Prenom"] = form.Prenom;
        return RedirectToAction(nameof(Merci));
    }

    public IActionResult Merci() => View();
}

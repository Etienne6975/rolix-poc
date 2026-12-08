using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RolixSite.Models;
using RolixSite.Services;

namespace RolixSite.Controllers;

/// <summary>US-02 : demande de devis en ligne, réservée aux clients connectés (prospect relié à leur fiche contact).</summary>
[Authorize]
public class DevisController(IRolixRepository repo, ILogger<DevisController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(Guid? montre, CancellationToken ct)
    {
        ViewBag.Montres = await repo.GetMontresAsync(ct);
        var form = new DemandeDevisForm { MontreId = montre };
        await RemplirClientAsync(form, ct);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DemandeDevisForm form, CancellationToken ct)
    {
        var montres = await repo.GetMontresAsync(ct);
        ViewBag.Montres = montres;
        if (!string.IsNullOrEmpty(form.SiteWeb)) return RedirectToAction(nameof(Merci)); // robot
        await RemplirClientAsync(form, ct);
        ModelState.Clear();
        if (!TryValidateModel(form)) return View(form);

        try
        {
            await repo.CreerDemandeDevisAsync(form, User.ContactId()!.Value, ct);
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

    /// <summary>Les coordonnées viennent du compte : le client ne les ressaisit pas.</summary>
    private async Task RemplirClientAsync(DemandeDevisForm form, CancellationToken ct)
    {
        var c = await repo.GetClientAsync(User.ContactId()!.Value, ct);
        if (c is null) return;
        (form.Prenom, form.Nom, form.Email) = (c.Prenom, c.Nom, c.Email);
        form.Telephone ??= c.Telephone;
    }
}

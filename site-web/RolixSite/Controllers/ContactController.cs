using Microsoft.AspNetCore.Mvc;
using RolixSite.Models;
using RolixSite.Services;

namespace RolixSite.Controllers;

/// <summary>US-03 : formulaire « Contactez-nous ». Ouvert à tous ; un client connecté voit ses coordonnées préremplies
/// et son message est relié à sa fiche contact. Chaque message devient un prospect dans le CRM.</summary>
public class ContactController(IRolixRepository repo, ILogger<ContactController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var form = new ContactForm();
        await RemplirClientAsync(form, ct);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactForm form, CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(form.SiteWeb)) return RedirectToAction(nameof(Merci)); // robot
        if (!ModelState.IsValid) return View(form);

        try
        {
            await repo.CreerContactAsync(form, User.ContactId(), ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Enregistrement du message de contact");
            ModelState.AddModelError("", "Votre message n'a pas pu être envoyé. Réessayez dans quelques minutes ou appelez l'une de nos boutiques.");
            return View(form);
        }

        TempData["Prenom"] = form.Prenom;
        return RedirectToAction(nameof(Merci));
    }

    public IActionResult Merci() => View();

    private async Task RemplirClientAsync(ContactForm form, CancellationToken ct)
    {
        if (User.ContactId() is not Guid id) return;
        var c = await repo.GetClientAsync(id, ct);
        if (c is null) return;
        (form.Prenom, form.Nom, form.Email, form.Telephone) = (c.Prenom, c.Nom, c.Email, c.Telephone);
    }
}

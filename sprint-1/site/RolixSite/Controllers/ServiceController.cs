using Microsoft.AspNetCore.Mvc;
using RolixSite.Models;
using RolixSite.Services;

namespace RolixSite.Controllers;

/// <summary>
/// US-07 : retour sous garantie / demande SAV en ligne, et suivi de la demande.
/// La demande arrive dans le CRM avec la prise en charge "À valider" (US-30).
/// </summary>
public class ServiceController(IRolixRepository repo, ILogger<ServiceController> logger) : Controller
{
    private async Task ChargerListesAsync(CancellationToken ct)
    {
        ViewBag.Montres = await repo.GetMontresAsync(ct);
        ViewBag.Boutiques = await repo.GetBoutiquesAsync(ct);
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        await ChargerListesAsync(ct);
        return View(new DemandeSavForm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DemandeSavForm form, CancellationToken ct)
    {
        await ChargerListesAsync(ct);
        if (!string.IsNullOrEmpty(form.SiteWeb)) return RedirectToAction(nameof(Index));
        if (form.TypeDemande is not (Choix.TypeGarantie or Choix.TypeReparation or Choix.TypeRevision))
            ModelState.AddModelError(nameof(form.TypeDemande), "Choisissez un type de demande.");
        if (form.DateAchat > DateTime.Today)
            ModelState.AddModelError(nameof(form.DateAchat), "La date d'achat ne peut pas être dans le futur.");
        if (!ModelState.IsValid) return View(form);

        try
        {
            var numero = await repo.CreerDemandeSavAsync(form, ct);
            TempData["Numero"] = numero;
            TempData["Email"] = form.Email;
            return RedirectToAction(nameof(Enregistree));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Création de la demande SAV");
            ModelState.AddModelError("", "Votre demande n'a pas pu être enregistrée. Réessayez dans quelques minutes ou appelez l'une de nos boutiques.");
            return View(form);
        }
    }

    public IActionResult Enregistree() =>
        TempData.Peek("Numero") is null ? RedirectToAction(nameof(Index)) : View();

    [HttpGet]
    public IActionResult Suivi(string? numero) => View(new SuiviForm { Numero = numero ?? "" });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Suivi(SuiviForm form, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(form);
        try
        {
            var resultat = await repo.GetSuiviAsync(form.Numero, form.Email, ct);
            if (resultat is null)
                ModelState.AddModelError("", "Aucune demande ne correspond à ce numéro et à cet e-mail. Vérifiez le numéro reçu lors de votre demande.");
            ViewBag.Resultat = resultat;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Suivi de demande");
            ModelState.AddModelError("", "Le suivi est momentanément indisponible. Réessayez dans quelques minutes.");
        }
        return View(form);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RolixSite.Models;
using RolixSite.Services;

namespace RolixSite.Controllers;

/// <summary>
/// US-07 : retour sous garantie / demande SAV en ligne, et suivi de la demande.
/// La demande arrive dans le CRM avec la prise en charge "À valider" (US-30), reliée à la fiche contact du client connecté.
/// </summary>
[Authorize]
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
        var form = new DemandeSavForm();
        await RemplirClientAsync(form, ct);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DemandeSavForm form, CancellationToken ct)
    {
        await ChargerListesAsync(ct);
        if (!string.IsNullOrEmpty(form.SiteWeb)) return RedirectToAction(nameof(Index));
        await RemplirClientAsync(form, ct);
        ModelState.Clear();
        TryValidateModel(form);
        if (form.TypeDemande is not (Choix.TypeGarantie or Choix.TypeReparation or Choix.TypeRevision))
            ModelState.AddModelError(nameof(form.TypeDemande), "Choisissez un type de demande.");
        if (form.DateAchat > DateTime.Today)
            ModelState.AddModelError(nameof(form.DateAchat), "La date d'achat ne peut pas être dans le futur.");
        if (!ModelState.IsValid) return View(form);

        try
        {
            var numero = await repo.CreerDemandeSavAsync(form, User.ContactId()!.Value, ct);
            TempData["Numero"] = numero;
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
    public async Task<IActionResult> Suivi(string? numero, CancellationToken ct)
    {
        var form = new SuiviForm { Numero = numero ?? "" };
        if (!string.IsNullOrWhiteSpace(numero)) await ChercherAsync(form, ct);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Suivi(SuiviForm form, CancellationToken ct)
    {
        if (ModelState.IsValid) await ChercherAsync(form, ct);
        return View(form);
    }

    private async Task ChercherAsync(SuiviForm form, CancellationToken ct)
    {
        try
        {
            var resultat = await repo.GetSuiviAsync(form.Numero, User.ContactId()!.Value, ct);
            if (resultat is null)
                ModelState.AddModelError("", "Aucune de vos demandes ne porte ce numéro. Retrouvez toutes vos demandes dans Mon compte.");
            ViewBag.Resultat = resultat;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Suivi de demande");
            ModelState.AddModelError("", "Le suivi est momentanément indisponible. Réessayez dans quelques minutes.");
        }
    }

    /// <summary>Les coordonnées viennent du compte : le client ne les ressaisit pas.</summary>
    private async Task RemplirClientAsync(DemandeSavForm form, CancellationToken ct)
    {
        var c = await repo.GetClientAsync(User.ContactId()!.Value, ct);
        if (c is null) return;
        (form.Prenom, form.Nom, form.Email) = (c.Prenom, c.Nom, c.Email);
        form.Telephone ??= c.Telephone;
    }
}

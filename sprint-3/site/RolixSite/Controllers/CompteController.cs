using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RolixSite.Models;
using RolixSite.Services;

namespace RolixSite.Controllers;

/// <summary>
/// « Mon compte » (maquette SAE, diapo 9). Un compte client = une fiche contact du CRM :
/// les demandes SAV, demandes de devis, devis, commandes et factures reliées au contact s'affichent ici.
/// </summary>
public class CompteController(IRolixRepository repo, ILogger<CompteController> logger) : Controller
{
    [Authorize]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        try
        {
            return View(await repo.GetEspaceClientAsync(User.ContactId()!.Value, ct));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Chargement de l'espace client");
            ViewBag.Erreur = true;
            return View(model: null);
        }
    }

    [HttpGet]
    public IActionResult Connexion(string? returnUrl) =>
        User.Identity?.IsAuthenticated == true ? RedirectToAction(nameof(Index)) : View(new ConnexionForm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Connexion(ConnexionForm form, string? returnUrl, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(form);
        try
        {
            var client = await repo.TrouverClientAsync(form.Email, ct);
            if (client is null || !MotDePasse.Verifier(form.MotDePasse, client.EmpreinteMotDePasse))
            {
                ModelState.AddModelError("", "E-mail ou mot de passe incorrect.");
                return View(form);
            }
            await SeConnecterAsync(client);
            try { await repo.EnregistrerConnexionAsync(client.ContactId, ct); }
            catch (Exception ex) { logger.LogWarning(ex, "Date de dernière connexion non enregistrée"); }
            return Retour(returnUrl);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Connexion client");
            ModelState.AddModelError("", "La connexion est momentanément indisponible. Réessayez dans quelques minutes.");
            return View(form);
        }
    }

    [HttpGet]
    public IActionResult Inscription(string? returnUrl) =>
        User.Identity?.IsAuthenticated == true ? RedirectToAction(nameof(Index)) : View(new InscriptionForm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inscription(InscriptionForm form, string? returnUrl, CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(form.SiteWeb)) return RedirectToAction("Index", "Home"); // robot
        if (!ModelState.IsValid) return View(form);
        try
        {
            var client = await repo.CreerCompteAsync(form, MotDePasse.Empreinte(form.MotDePasse), ct);
            await SeConnecterAsync(client);
            TempData["Bienvenue"] = true;
            return Retour(returnUrl);
        }
        catch (CompteExistantException)
        {
            ModelState.AddModelError(nameof(form.Email), "Un compte existe déjà avec cet e-mail. Connectez-vous.");
            return View(form);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Création de compte client");
            ModelState.AddModelError("", "Votre compte n'a pas pu être créé. Réessayez dans quelques minutes.");
            return View(form);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deconnexion()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private Task SeConnecterAsync(ClientCompte client) =>
        HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, ClientConnecte.Principal(client),
            new AuthenticationProperties { IsPersistent = true });

    private IActionResult Retour(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
}

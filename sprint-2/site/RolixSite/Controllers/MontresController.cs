using Microsoft.AspNetCore.Mvc;
using RolixSite.Services;

namespace RolixSite.Controllers;

/// <summary>US-01 : catalogue des montres, filtrable par collection.</summary>
public class MontresController(IRolixRepository repo) : Controller
{
    public async Task<IActionResult> Index(Guid? collection, CancellationToken ct)
    {
        var collections = await repo.GetCollectionsAsync(ct);
        var montres = await repo.GetMontresAsync(ct);
        ViewBag.Collections = collections;
        ViewBag.CollectionActive = collections.FirstOrDefault(c => c.Id == collection);
        return View(collection is null ? montres : montres.Where(m => m.CollectionId == collection).ToList());
    }

    /// <summary>Photo de la montre lue dans le CRM. L'adresse contient la version : le navigateur peut la garder en cache.</summary>
    [ResponseCache(Duration = 31536000, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Photo(Guid id, CancellationToken ct)
    {
        var photo = await repo.GetPhotoAsync(id, ct);
        return photo is null ? NotFound() : File(photo, "image/jpeg");
    }

    public async Task<IActionResult> Detail(Guid id, CancellationToken ct)
    {
        var montres = await repo.GetMontresAsync(ct);
        var montre = montres.FirstOrDefault(m => m.Id == id);
        if (montre is null) return NotFound();
        ViewBag.Autres = montres.Where(m => m.CollectionId == montre.CollectionId && m.Id != id).Take(3).ToList();
        ViewBag.Collection = (await repo.GetCollectionsAsync(ct)).FirstOrDefault(c => c.Id == montre.CollectionId);
        return View(montre);
    }
}

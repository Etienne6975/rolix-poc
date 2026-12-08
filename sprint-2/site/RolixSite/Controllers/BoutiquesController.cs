using Microsoft.AspNetCore.Mvc;
using RolixSite.Services;

namespace RolixSite.Controllers;

public class BoutiquesController(IRolixRepository repo) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await repo.GetBoutiquesAsync(ct));
}

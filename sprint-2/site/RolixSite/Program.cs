using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using RolixSite.Options;
using RolixSite.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

// Comptes clients : cookie de session, la fiche contact du CRM porte le compte.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Compte/Connexion";
        o.LogoutPath = "/Compte/Deconnexion";
        o.Cookie.Name = "rolix.client";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.ExpireTimeSpan = TimeSpan.FromDays(14);
        o.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

// En ligne sur Azure App Service : les clés de chiffrement (cookies de connexion, connexion au CRM gardée)
// sont rangées dans le stockage persistant /home, pour survivre aux redémarrages du site.
var homeAzure = Environment.GetEnvironmentVariable("HOME");
if (Environment.GetEnvironmentVariable("WEBSITE_SITE_NAME") is not null && homeAzure is not null)
    builder.Services.AddDataProtection()
        .SetApplicationName("RolixSite")
        .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(homeAzure, "ASP.NET", "DataProtection-Keys")));
builder.Services.Configure<DataverseOptions>(builder.Configuration.GetSection(DataverseOptions.Section));

// Dataverse si la connexion est configurée, sinon données de démonstration.
builder.Services.AddHttpClient<DataverseClient>();
var dvOptions = builder.Configuration.GetSection(DataverseOptions.Section).Get<DataverseOptions>() ?? new();
if (dvOptions.UsesDeviceLogin && !dvOptions.DemoMode)
{
    // Connexion par code : démarre au lancement pour afficher le code dans la console.
    builder.Services.AddSingleton<DeviceLoginTokenProvider>();
    builder.Services.AddHostedService(sp => sp.GetRequiredService<DeviceLoginTokenProvider>());
}
builder.Services.AddSingleton<DemoRepository>();
builder.Services.AddTransient<DataverseRepository>();
builder.Services.AddTransient<IRolixRepository>(sp =>
{
    var o = sp.GetRequiredService<IOptions<DataverseOptions>>().Value;
    return o.IsConfigured && !o.DemoMode
        ? sp.GetRequiredService<DataverseRepository>()
        : sp.GetRequiredService<DemoRepository>();
});

var app = builder.Build();

var opts = app.Services.GetRequiredService<IOptions<DataverseOptions>>().Value;
if (opts.IsConfigured && !opts.DemoMode)
    app.Logger.LogInformation("ROLIX : données lues dans Dataverse ({Url}), authentification {Auth}",
        opts.Url, opts.ModeAuthentification);
else
    app.Logger.LogInformation("ROLIX : mode démonstration (connexion Dataverse non configurée)");

var fr = new CultureInfo("fr-CH");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(fr),
    SupportedCultures = [fr],
    SupportedUICultures = [fr],
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/Home/Introuvable");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/favicon.ico", () => Results.Redirect("/favicon.svg", permanent: true));
app.MapControllerRoute("montre", "montres/{id:guid}", new { controller = "Montres", action = "Detail" });
app.MapControllerRoute("photo", "montres/{id:guid}/photo", new { controller = "Montres", action = "Photo" });
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.Run();

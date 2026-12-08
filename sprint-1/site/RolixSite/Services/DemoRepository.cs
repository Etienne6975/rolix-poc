using System.Collections.Concurrent;
using System.Globalization;
using RolixSite.Models;

namespace RolixSite.Services;

/// <summary>
/// Données de démonstration (copie du catalogue du CRM ROLIX) utilisées tant que
/// la connexion Dataverse n'est pas configurée. Les demandes sont gardées en mémoire.
/// </summary>
public class DemoRepository : IRolixRepository
{
    private static readonly Collection Royale = new(Guid.Parse("10000000-0000-0000-0000-000000000001"), "Collection Royale",
        "Collection phare : art horloger raffiné et matériaux précieux, réservée aux connaisseurs.", "Prestige");
    private static readonly Collection Sport = new(Guid.Parse("10000000-0000-0000-0000-000000000002"), "Collection Sportive de Haute Performance",
        "Montres robustes pour conditions extrêmes, précision inégalée.", "Sport / Performance");
    private static readonly Collection Limitee = new(Guid.Parse("10000000-0000-0000-0000-000000000003"), "Collection Édition Limitée",
        "Pièces exclusives en quantités limitées (événements, partenariats).", "Exclusivité / Collection");

    private static readonly List<Collection> Collections = [Royale, Sport, Limitee];

    private static readonly List<Montre> Montres =
    [
        M(1, "Royale Grande Complication Platine", "RLX-ROY-002", 145000, Royale, "Manufacture RLX-GC9, quantième perpétuel, répétition minutes", "Platine 950", 43, 30, 60, "Grande complication : quantième perpétuel, phases de lune et répétition minutes."),
        M(2, "Royale Tourbillon Or Rose", "RLX-ROY-001", 85000, Royale, "Manufacture RLX-T1, tourbillon, remontage manuel", "Or rose 18 carats", 41, 30, 72, "Tourbillon visible à 6h, cadran guilloché main, bracelet alligator."),
        M(3, "Édition Limitée 1897 Héritage (127 ex.)", "RLX-LIM-001", 68000, Limitee, "Manufacture RLX-H1897, remontage manuel", "Or jaune 18 carats", 38, 30, 50, "Réédition du modèle fondateur de 1897, 127 exemplaires numérotés."),
        M(4, "Édition Limitée Genève Lac (50 ex.)", "RLX-LIM-002", 54000, Limitee, "RLX-A2 automatique", "Or blanc et nacre", 37, 50, 48, "Cadran nacre bleue inspiré du Léman, 50 exemplaires."),
        M(5, "Royale Classique Or Blanc", "RLX-ROY-003", 42000, Royale, "Manufacture RLX-A2, automatique", "Or blanc 18 carats", 39, 50, 48, "Classique trois aiguilles, cadran laqué blanc, index appliques or."),
        M(6, "Sport Chrono Racing Titane", "RLX-SPO-002", 18900, Sport, "RLX-C7 chronographe automatique roue à colonnes", "Titane grade 5", 44, 100, 60, "Chronographe course, échelle tachymétrique, bracelet caoutchouc."),
        M(7, "Sport Altitude GMT", "RLX-SPO-003", 15400, Sport, "RLX-G3 automatique GMT", "Acier et céramique", 40, 100, 55, "Second fuseau horaire, lunette 24h bicolore."),
        M(8, "Sport Abysse 300m", "RLX-SPO-001", 12500, Sport, "RLX-S5 automatique, certifié chronomètre", "Acier 904L", 42, 300, 70, "Plongée 300 m, lunette céramique unidirectionnelle, valve à hélium."),
    ];

    private static readonly List<Boutique> Boutiques =
    [
        new(Guid.Parse("20000000-0000-0000-0000-000000000001"), "Boutique Geneviève", null, null, null, null),
        new(Guid.Parse("20000000-0000-0000-0000-000000000002"), "Boutique Lausagne", null, null, null, null),
    ];

    private static readonly ConcurrentDictionary<string, (string Email, SuiviResultat Suivi)> Demandes = new(
        new Dictionary<string, (string, SuiviResultat)>
        {
            ["CAS-DEMO-0001"] = ("demo@rolix.ch", new SuiviResultat("CAS-DEMO-0001",
                "Réparation - Sport Chrono Racing Titane (RLX-C7-04812)", "Sport Chrono Racing Titane",
                DateTime.Today.AddDays(-12), false, Choix.PriseEnChargeAcceptee, 721000003)),
        });

    private static int _compteur = 1;

    private static Montre M(int n, string nom, string reference, decimal prix, Collection c, string mouvement,
        string materiau, int diametre, int etancheite, int reserve, string description) =>
        new(Guid.Parse($"30000000-0000-0000-0000-{n:D12}"), nom, reference, prix,
            prix.ToString("N2", CultureInfo.GetCultureInfo("fr-CH")) + " CHF", description,
            c.Id, c.Nom, mouvement, materiau, diametre, etancheite, reserve);

    public bool EstConnecte => false;

    public Task<IReadOnlyList<Collection>> GetCollectionsAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Collection>>(Collections);

    public Task<IReadOnlyList<Montre>> GetMontresAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Montre>>(Montres);

    public Task<IReadOnlyList<Boutique>> GetBoutiquesAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Boutique>>(Boutiques);

    public Task CreerDemandeDevisAsync(DemandeDevisForm form, CancellationToken ct = default) => Task.CompletedTask;

    public Task<string> CreerDemandeSavAsync(DemandeSavForm f, CancellationToken ct = default)
    {
        var numero = $"CAS-DEMO-{Interlocked.Increment(ref _compteur):D4}";
        var montre = Montres.FirstOrDefault(m => m.Id == f.MontreId);
        Demandes[numero] = (f.Email.Trim(), new SuiviResultat(numero, $"Demande - {montre?.Nom}", montre?.Nom,
            DateTime.Today, false, Choix.PriseEnChargeAValider, Choix.Etapes[0].Valeur));
        return Task.FromResult(numero);
    }

    public Task<SuiviResultat?> GetSuiviAsync(string numero, string email, CancellationToken ct = default)
    {
        if (Demandes.TryGetValue(numero.Trim().ToUpperInvariant(), out var d) &&
            string.Equals(d.Email, email.Trim(), StringComparison.OrdinalIgnoreCase))
            return Task.FromResult<SuiviResultat?>(d.Suivi);
        return Task.FromResult<SuiviResultat?>(null);
    }
}

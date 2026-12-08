using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Html;

namespace RolixSite.Services;

/// <summary>
/// Dessine un cadran de montre en SVG à partir du matériau du boîtier (colonne rlx_materiau).
/// Aucune photo n'est nécessaire : chaque fiche du catalogue obtient un cadran à ses couleurs.
/// </summary>
public static class Cadran
{
    private record Teintes(string Boitier, string BoitierClair, string Fond, string Encre, string Aiguilles, string Trotteuse);

    private static Teintes Pour(string? materiau)
    {
        var m = (materiau ?? "").ToLowerInvariant();
        if (m.Contains("nacre")) return new("#cfd5db", "#f4f6f8", "#9db6cc", "#14263d", "#f7f7f5", "#a8864a");
        if (m.Contains("rose")) return new("#c39582", "#ecd3c6", "#f3ece4", "#3a2a24", "#6b4a3c", "#8f2f2f");
        if (m.Contains("jaune")) return new("#c9a45a", "#ecd9a6", "#efe5cc", "#3b2f17", "#4c3a16", "#1f3550");
        if (m.Contains("platine")) return new("#bfc4ca", "#eef0f2", "#173a2b", "#e8e2d2", "#e8e2d2", "#a8864a");
        if (m.Contains("blanc")) return new("#cfd2d6", "#f6f7f8", "#fbfbf9", "#1b2434", "#1b2434", "#a8864a");
        if (m.Contains("titane")) return new("#7f858b", "#b9bec3", "#2a2d31", "#e9ecee", "#e9ecee", "#d0712b");
        if (m.Contains("céramique") || m.Contains("ceramique")) return new("#a3a9b0", "#dde1e5", "#183551", "#eef2f5", "#eef2f5", "#c0392b");
        if (m.Contains("acier")) return new("#aeb4bb", "#e4e7ea", "#0f2a45", "#e9eef3", "#e9eef3", "#a8864a");
        return new("#b8bdc3", "#e9ebee", "#13261d", "#e9ebee", "#e9ebee", "#a8864a");
    }

    /// <param name="materiau">Matériau du boîtier, sert à choisir les teintes.</param>
    /// <param name="id">Préfixe unique (dégradés SVG) ; un cadran "vivant" reçoit data-live.</param>
    /// <param name="vivant">true : les aiguilles suivent l'heure de Genève (script site.js).</param>
    /// <param name="titre">Texte alternatif.</param>
    public static IHtmlContent Svg(string? materiau, string id, bool vivant = false, string? titre = null)
    {
        var t = Pour(materiau);
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.Append($"<svg class=\"cadran\" viewBox=\"0 0 200 200\" role=\"img\" aria-label=\"{System.Net.WebUtility.HtmlEncode(titre ?? "Cadran de montre ROLIX")}\"");
        if (vivant) sb.Append(" data-live=\"geneve\"");
        sb.Append('>');
        sb.Append($"<defs><radialGradient id=\"{id}-b\" cx=\"35%\" cy=\"30%\" r=\"80%\"><stop offset=\"0\" stop-color=\"{t.BoitierClair}\"/><stop offset=\"1\" stop-color=\"{t.Boitier}\"/></radialGradient>");
        sb.Append($"<radialGradient id=\"{id}-f\" cx=\"40%\" cy=\"35%\" r=\"75%\"><stop offset=\"0\" stop-color=\"{t.Fond}\" stop-opacity=\".82\"/><stop offset=\"1\" stop-color=\"{t.Fond}\"/></radialGradient></defs>");

        // Boîtier et lunette
        sb.Append($"<circle cx=\"100\" cy=\"100\" r=\"97\" fill=\"url(#{id}-b)\"/>");
        sb.Append($"<circle cx=\"100\" cy=\"100\" r=\"88\" fill=\"none\" stroke=\"{t.Boitier}\" stroke-width=\"2\" opacity=\".6\"/>");
        sb.Append($"<circle cx=\"100\" cy=\"100\" r=\"85\" fill=\"url(#{id}-f)\"/>");

        // Guillochage : cercles concentriques très fins
        sb.Append($"<g fill=\"none\" stroke=\"{t.Encre}\" stroke-width=\".35\" opacity=\".09\">");
        for (var r = 6.0; r < 70; r += 2.2) sb.Append($"<circle cx=\"100\" cy=\"100\" r=\"{r.ToString("0.0", inv)}\"/>");
        sb.Append("</g>");

        // Piste des minutes et index
        sb.Append($"<g stroke=\"{t.Encre}\">");
        for (var i = 0; i < 60; i++)
        {
            var a = i * 6 * Math.PI / 180;
            var majeur = i % 5 == 0;
            var r1 = majeur ? 66 : 79;
            var r2 = 82;
            var w = majeur ? (i == 0 ? 3.4 : 2.4) : .6;
            sb.Append($"<line x1=\"{(100 + r1 * Math.Sin(a)).ToString("0.00", inv)}\" y1=\"{(100 - r1 * Math.Cos(a)).ToString("0.00", inv)}\" " +
                      $"x2=\"{(100 + r2 * Math.Sin(a)).ToString("0.00", inv)}\" y2=\"{(100 - r2 * Math.Cos(a)).ToString("0.00", inv)}\" stroke-width=\"{w.ToString("0.0", inv)}\"/>");
        }
        sb.Append("</g>");

        // Signature du cadran
        sb.Append($"<text x=\"100\" y=\"58\" text-anchor=\"middle\" font-family=\"Bodoni Moda, Didot, serif\" font-size=\"11\" letter-spacing=\"2.5\" fill=\"{t.Encre}\">ROLIX</text>");
        sb.Append($"<text x=\"100\" y=\"146\" text-anchor=\"middle\" font-family=\"Jost, sans-serif\" font-size=\"5\" letter-spacing=\"1.6\" fill=\"{t.Encre}\" opacity=\".75\">GENÈVE</text>");

        // Aiguilles (10:10:30 par défaut)
        sb.Append($"<g class=\"aiguille-h\" style=\"transform:rotate(305deg)\"><path d=\"M97.6 104 L99 52 L101 52 L102.4 104 Z\" fill=\"{t.Aiguilles}\"/></g>");
        sb.Append($"<g class=\"aiguille-m\" style=\"transform:rotate(60deg)\"><path d=\"M98.4 106 L99.4 30 L100.6 30 L101.6 106 Z\" fill=\"{t.Aiguilles}\"/></g>");
        sb.Append($"<g class=\"aiguille-s\" style=\"transform:rotate(180deg)\"><line x1=\"100\" y1=\"118\" x2=\"100\" y2=\"24\" stroke=\"{t.Trotteuse}\" stroke-width=\".9\"/><circle cx=\"100\" cy=\"100\" r=\"2.6\" fill=\"{t.Trotteuse}\"/></g>");
        sb.Append($"<circle cx=\"100\" cy=\"100\" r=\"1\" fill=\"{t.BoitierClair}\"/>");
        sb.Append("</svg>");
        return new HtmlString(sb.ToString());
    }
}

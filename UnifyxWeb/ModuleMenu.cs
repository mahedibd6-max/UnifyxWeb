using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using UnifyxWeb.Data;

namespace UnifyxWeb;

// The module pages (kept in memory for the menu, home cards and pages; Admin clears it after a change).
public class ModuleMenu
{
    public const string CacheKey = "module-pages";
    // Slugs of the 8 built-in home cards, in their order (HR … Issue tracking).
    public static readonly string[] BuiltInSlugs = { "hr", "payroll", "inventory", "purchase", "sales", "accounts", "asset", "issue-tracking" };

    private readonly SiteDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly Lang _lang;
    private List<ModulePage>? _items;

    public ModuleMenu(SiteDbContext db, IMemoryCache cache, Lang lang) { _db = db; _cache = cache; _lang = lang; }

    public List<ModulePage> Items => _items ??= _cache.GetOrCreate(CacheKey, e =>
    {
        e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
        try
        {
            return _db.ModulePages.AsNoTracking().Where(x => x.IsActive)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToList();
        }
        catch (Exception) { return new List<ModulePage>(); }   // database not ready
    })!;

    public ModulePage? Find(string? slug) =>
        string.IsNullOrWhiteSpace(slug) ? null : Items.FirstOrDefault(x => string.Equals(x.Slug, slug.Trim(), StringComparison.OrdinalIgnoreCase));

    // Link of an active module page, or null when there is none (the card is then not a link).
    public string? LinkOf(string? slug) => Find(slug) is { } m ? Link(m) : null;
    public string Link(ModulePage m) => _lang.Url("Modules/" + m.Slug);

    public string Name(ModulePage m) => Pick(m.NameEn, m.NameBn);
    public string Headline(ModulePage m) => Pick(m.HeadlineEn, m.HeadlineBn) is { Length: > 0 } h ? h : Name(m);
    public string Intro(ModulePage m) => Pick(m.IntroEn, m.IntroBn);
    public string SeoTitle(ModulePage m) => Pick(m.SeoTitleEn, m.SeoTitleBn);
    public string SeoDescription(ModulePage m) => Pick(m.SeoDescriptionEn, m.SeoDescriptionBn);
    public string[] Features(ModulePage m) => Lines(Pick(m.FeaturesEn, m.FeaturesBn));
    public string[] Audience(ModulePage m) => Lines(Pick(m.AudienceEn, m.AudienceBn));

    // "question | answer" lines.
    public List<(string Q, string A)> Faq(ModulePage m) =>
        Lines(Pick(m.FaqEn, m.FaqBn)).Select(l => l.Split('|', 2)).Where(p => p.Length == 2 && p[0].Trim().Length > 0)
            .Select(p => (p[0].Trim(), p[1].Trim())).ToList();

    public List<ModulePage> RelatedOf(ModulePage m) =>
        (m.Related ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Find).Where(x => x != null && x.Id != m.Id).Select(x => x!).ToList();

    private static string[] Lines(string s) => s.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private string Pick(string? en, string? bn) =>
        (_lang.IsBangla && !string.IsNullOrWhiteSpace(bn) ? bn : en) ?? "";

    public static void Clear(IMemoryCache cache) => cache.Remove(CacheKey);
}

using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using UnifyxWeb.Data;

namespace UnifyxWeb.Pages.Admin;

// Module pages (/en/Modules/<slug>): one page per module for visitors and search engines.
public class ModulePagesModel : PageModel
{
    private readonly SiteDbContext _db;
    private readonly ImageStore _images;
    private readonly IMemoryCache _cache;
    public ModulePagesModel(SiteDbContext db, ImageStore images, IMemoryCache cache) { _db = db; _images = images; _cache = cache; }

    public List<ModulePage> Items { get; set; } = new();
    [BindProperty] public ModulePage Input { get; set; } = new();
    [BindProperty] public IFormFile? Image { get; set; }
    [BindProperty] public bool RemoveImage { get; set; }
    [TempData] public string? Saved { get; set; }

    public async Task OnGetAsync(int? edit)
    {
        Items = await _db.ModulePages.AsNoTracking().OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync();
        if (edit.HasValue) Input = Items.FirstOrDefault(x => x.Id == edit) ?? new ModulePage();
        else Input = new ModulePage { SortOrder = Items.Count == 0 ? 1 : Items.Max(x => x.SortOrder) + 1 };
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        string slug = string.IsNullOrWhiteSpace(Input.Slug) ? MakeSlug(Input.NameEn) : Input.Slug.Trim().ToLowerInvariant();
        ModelState.Remove("Input.Slug");
        if (slug.Length == 0 || !Regex.IsMatch(slug, @"^[a-z0-9]+(-[a-z0-9]+)*$"))
            ModelState.AddModelError("Input.Slug", "Page address: use small English letters, numbers and dashes, e.g. payroll");
        else if (await _db.ModulePages.AnyAsync(x => x.Slug == slug && x.Id != Input.Id))
            ModelState.AddModelError("Input.Slug", "Another module page already uses this address.");

        string? path = null, error = null;
        if (ModelState.IsValid) (path, error) = await _images.SaveAsync(Image);
        if (error != null) ModelState.AddModelError(nameof(Image), error);
        if (!ModelState.IsValid) { var keep = Input; await OnGetAsync(null); Input = keep; return Page(); }

        var row = Input.Id == 0 ? null : await _db.ModulePages.FindAsync(Input.Id);
        if (row == null) { row = new ModulePage(); _db.ModulePages.Add(row); }
        row.Slug = slug;
        row.Icon = T(Input.Icon);
        row.NameEn = Input.NameEn.Trim(); row.NameBn = T(Input.NameBn);
        row.HeadlineEn = T(Input.HeadlineEn); row.HeadlineBn = T(Input.HeadlineBn);
        row.IntroEn = T(Input.IntroEn); row.IntroBn = T(Input.IntroBn);
        row.FeaturesEn = T(Input.FeaturesEn); row.FeaturesBn = T(Input.FeaturesBn);
        row.AudienceEn = T(Input.AudienceEn); row.AudienceBn = T(Input.AudienceBn);
        row.FaqEn = T(Input.FaqEn); row.FaqBn = T(Input.FaqBn);
        row.SeoTitleEn = T(Input.SeoTitleEn); row.SeoTitleBn = T(Input.SeoTitleBn);
        row.SeoDescriptionEn = T(Input.SeoDescriptionEn); row.SeoDescriptionBn = T(Input.SeoDescriptionBn);
        row.Related = T(Input.Related)?.ToLowerInvariant();
        row.SortOrder = Input.SortOrder; row.IsActive = Input.IsActive; row.UpdatedAt = DateTime.Now;
        if (path != null) { _images.Delete(row.ImagePath); row.ImagePath = path; }
        else if (RemoveImage) { _images.Delete(row.ImagePath); row.ImagePath = null; }
        await _db.SaveChangesAsync();
        ModuleMenu.Clear(_cache);
        Saved = "Saved. The page and the menu show it now.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var row = await _db.ModulePages.FindAsync(id);
        if (row != null) { _images.Delete(row.ImagePath); _db.ModulePages.Remove(row); await _db.SaveChangesAsync(); ModuleMenu.Clear(_cache); Saved = "Deleted."; }
        return RedirectToPage();
    }

    private static string? T(string? s) { s = s?.Trim(); return string.IsNullOrEmpty(s) ? null : s; }

    private static string MakeSlug(string? name)
    {
        var s = Regex.Replace((name ?? "").ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
        return s.Length > 60 ? s[..60].Trim('-') : s;
    }
}

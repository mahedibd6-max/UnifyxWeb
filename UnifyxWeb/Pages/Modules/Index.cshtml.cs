using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnifyxWeb.Data;

namespace UnifyxWeb.Pages.Modules;

// /en/Modules → all modules;  /en/Modules/<slug> → one module's page.
public class IndexModel : PageModel
{
    private readonly ModuleMenu _menu;
    public IndexModel(ModuleMenu menu) => _menu = menu;

    public List<ModulePage> Items { get; set; } = new();
    public ModulePage? One { get; set; }

    public IActionResult OnGet(string? slug)
    {
        Items = _menu.Items;
        if (string.IsNullOrEmpty(slug)) return Page();
        One = _menu.Find(slug);
        return One == null ? NotFound() : Page();
    }
}

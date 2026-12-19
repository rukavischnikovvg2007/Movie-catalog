using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data;
using MyWebApp.Models;

namespace MyWebApp.Pages.References;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public IndexModel(ApplicationDbContext db) => _db = db;

    public List<Genre> Genres { get; set; } = new();
    public List<Director> Directors { get; set; } = new();
    public List<Studio> Studios { get; set; } = new();
    public List<Actor> Actors { get; set; } = new();

    [BindProperty] public string NewGenre { get; set; } = string.Empty;
    [BindProperty] public string NewDirector { get; set; } = string.Empty;
    [BindProperty] public string NewStudio { get; set; } = string.Empty;
    [BindProperty] public string NewActor { get; set; } = string.Empty;

    public async Task OnGetAsync() => await LoadAsync();

    public async Task<IActionResult> OnPostAddGenreAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewGenre))
        {
            _db.Genres.Add(new Genre { Name = NewGenre.Trim() });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddDirectorAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewDirector))
        {
            _db.Directors.Add(new Director { Name = NewDirector.Trim() });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddStudioAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewStudio))
        {
            _db.Studios.Add(new Studio { Name = NewStudio.Trim() });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddActorAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewActor))
        {
            _db.Actors.Add(new Actor { Name = NewActor.Trim() });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteGenreAsync(int id)
    {
        var g = await _db.Genres.FindAsync(id);
        if (g != null) { _db.Genres.Remove(g); await _db.SaveChangesAsync(); }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteDirectorAsync(int id)
    {
        var d = await _db.Directors.FindAsync(id);
        if (d != null) { _db.Directors.Remove(d); await _db.SaveChangesAsync(); }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteStudioAsync(int id)
    {
        var s = await _db.Studios.FindAsync(id);
        if (s != null) { _db.Studios.Remove(s); await _db.SaveChangesAsync(); }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteActorAsync(int id)
    {
        var a = await _db.Actors.FindAsync(id);
        if (a != null) { _db.Actors.Remove(a); await _db.SaveChangesAsync(); }
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        Genres = await _db.Genres.OrderBy(x => x.Name).ToListAsync();
        Directors = await _db.Directors.OrderBy(x => x.Name).ToListAsync();
        Studios = await _db.Studios.OrderBy(x => x.Name).ToListAsync();
        Actors = await _db.Actors.OrderBy(x => x.Name).ToListAsync();
    }
}
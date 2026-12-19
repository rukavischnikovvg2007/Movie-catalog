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

    [TempData]
    public string? Message { get; set; }

    public async Task OnGetAsync() => await LoadAsync();

    public async Task<IActionResult> OnPostAddGenreAsync()
    {
        var name = NewGenre?.Trim();
        if (!string.IsNullOrWhiteSpace(name))
        {
            var exists = await _db.Genres.AnyAsync(g => g.Name.ToLower() == name.ToLower());
            if (exists) { Message = "Такой жанр уже есть."; return RedirectToPage(); }

            _db.Genres.Add(new Genre { Name = name });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddDirectorAsync()
    {
        var name = NewDirector?.Trim();
        if (!string.IsNullOrWhiteSpace(name))
        {
            var exists = await _db.Directors.AnyAsync(d => d.Name.ToLower() == name.ToLower());
            if (exists) { Message = "Такой режиссёр уже есть."; return RedirectToPage(); }

            _db.Directors.Add(new Director { Name = name });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddStudioAsync()
    {
        var name = NewStudio?.Trim();
        if (!string.IsNullOrWhiteSpace(name))
        {
            var exists = await _db.Studios.AnyAsync(s => s.Name.ToLower() == name.ToLower());
            if (exists) { Message = "Такая студия уже есть."; return RedirectToPage(); }

            _db.Studios.Add(new Studio { Name = name });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddActorAsync()
    {
        var name = NewActor?.Trim();
        if (!string.IsNullOrWhiteSpace(name))
        {
            var exists = await _db.Actors.AnyAsync(a => a.Name.ToLower() == name.ToLower());
            if (exists) { Message = "Такой актёр уже есть."; return RedirectToPage(); }

            _db.Actors.Add(new Actor { Name = name });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteGenreAsync(int id)
    {
        var used = await _db.Movies.AnyAsync(m => m.GenreId == id);
        if (used) { Message = "Нельзя удалить жанр: он используется в фильмах."; return RedirectToPage(); }

        var g = await _db.Genres.FindAsync(id);
        if (g != null) { _db.Genres.Remove(g); await _db.SaveChangesAsync(); }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteDirectorAsync(int id)
    {
        var used = await _db.Movies.AnyAsync(m => m.DirectorId == id);
        if (used) { Message = "Нельзя удалить режиссёра: он используется в фильмах."; return RedirectToPage(); }

        var d = await _db.Directors.FindAsync(id);
        if (d != null) { _db.Directors.Remove(d); await _db.SaveChangesAsync(); }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteStudioAsync(int id)
    {
        var used = await _db.Movies.AnyAsync(m => m.StudioId == id);
        if (used) { Message = "Нельзя удалить студию: она используется в фильмах."; return RedirectToPage(); }

        var s = await _db.Studios.FindAsync(id);
        if (s != null) { _db.Studios.Remove(s); await _db.SaveChangesAsync(); }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteActorAsync(int id)
    {
        var used = await _db.Movies.AnyAsync(m => m.ActorId == id);
        if (used) { Message = "Нельзя удалить актёра: он используется в фильмах."; return RedirectToPage(); }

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
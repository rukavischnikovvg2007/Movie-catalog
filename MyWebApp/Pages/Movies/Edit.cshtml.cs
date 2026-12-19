using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data;
using MyWebApp.Models;

namespace MyWebApp.Pages.Movies;

[Authorize]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public EditModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Movie Movie { get; set; } = new();

    public SelectList Genres { get; set; } = default!;
    public SelectList Directors { get; set; } = default!;
    public SelectList Studios { get; set; } = default!;
    public SelectList Actors { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie == null) return NotFound();

        Movie = movie;
        await LoadListsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadListsAsync();
            return Page();
        }

        _db.Attach(Movie).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }

    private async Task LoadListsAsync()
    {
        Genres = new SelectList(await _db.Genres.OrderBy(g => g.Name).ToListAsync(), "Id", "Name");
        Directors = new SelectList(await _db.Directors.OrderBy(d => d.Name).ToListAsync(), "Id", "Name");
        Studios = new SelectList(await _db.Studios.OrderBy(s => s.Name).ToListAsync(), "Id", "Name");
        Actors = new SelectList(await _db.Actors.OrderBy(a => a.Name).ToListAsync(), "Id", "Name");
    }
}
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data;
using MyWebApp.Models;

namespace MyWebApp.Pages.Movies;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DeleteModel(ApplicationDbContext db) => _db = db;

    public Movie? Movie { get; set; }

    private bool CanDelete(Movie movie)
    {
        if (User.IsInRole("Admin")) return true;
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return movie.OwnerId == userId;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Movie = await _db.Movies
            .Include(m => m.Genre)
            .Include(m => m.Director)
            .Include(m => m.Studio)
            .Include(m => m.Actor)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (Movie == null) return NotFound();
        if (!CanDelete(Movie)) return Forbid();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        if (!CanDelete(movie)) return Forbid();

        _db.Movies.Remove(movie);
        await _db.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}
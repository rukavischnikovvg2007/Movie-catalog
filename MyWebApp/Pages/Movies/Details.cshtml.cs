using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data;
using MyWebApp.Models;

namespace MyWebApp.Pages.Movies;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DetailsModel(ApplicationDbContext db) => _db = db;

    public Movie? Movie { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Movie = await _db.Movies
            .Include(m => m.Genre)
            .Include(m => m.Director)
            .Include(m => m.Studio)
            .Include(m => m.Actor)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (Movie == null) return NotFound();
        return Page();
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data;
using MyWebApp.Models;

namespace MyWebApp.Pages.Movies;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db) => _db = db;

    public List<Movie> Movies { get; set; } = new();
    public List<Genre> Genres { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? GenreId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? YearFrom { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? YearTo { get; set; }

    public async Task OnGetAsync()
    {
        Genres = await _db.Genres.OrderBy(g => g.Name).ToListAsync();

        var query = _db.Movies
            .Include(m => m.Genre)
            .Include(m => m.Director)
            .Include(m => m.Studio)
            .Include(m => m.Actor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(m => m.Title.Contains(Search));

        if (GenreId.HasValue)
            query = query.Where(m => m.GenreId == GenreId);

        if (YearFrom.HasValue)
            query = query.Where(m => m.Year >= YearFrom);

        if (YearTo.HasValue)
            query = query.Where(m => m.Year <= YearTo);

        Movies = await query.OrderByDescending(m => m.Year).ToListAsync();
    }
}
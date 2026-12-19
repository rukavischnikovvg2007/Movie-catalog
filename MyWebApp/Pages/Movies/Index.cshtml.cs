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
    public List<Director> Directors { get; set; } = new();
    public List<Studio> Studios { get; set; } = new();
    public List<Actor> Actors { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? GenreId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? DirectorId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? StudioId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? ActorId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? YearFrom { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? YearTo { get; set; }

    [BindProperty(SupportsGet = true)]
    public double? RatingFrom { get; set; }

    [BindProperty(SupportsGet = true)]
    public double? RatingTo { get; set; }

    public async Task OnGetAsync()
    {
        Genres = await _db.Genres.OrderBy(g => g.Name).ToListAsync();
        Directors = await _db.Directors.OrderBy(d => d.Name).ToListAsync();
        Studios = await _db.Studios.OrderBy(s => s.Name).ToListAsync();
        Actors = await _db.Actors.OrderBy(a => a.Name).ToListAsync();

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

        if (DirectorId.HasValue)
            query = query.Where(m => m.DirectorId == DirectorId);

        if (StudioId.HasValue)
            query = query.Where(m => m.StudioId == StudioId);

        if (ActorId.HasValue)
            query = query.Where(m => m.ActorId == ActorId);

        if (YearFrom.HasValue)
            query = query.Where(m => m.Year >= YearFrom);

        if (YearTo.HasValue)
            query = query.Where(m => m.Year <= YearTo);

        if (RatingFrom.HasValue)
            query = query.Where(m => m.Rating >= RatingFrom);

        if (RatingTo.HasValue)
            query = query.Where(m => m.Rating <= RatingTo);

        Movies = await query.OrderByDescending(m => m.Year).ToListAsync();
    }
}
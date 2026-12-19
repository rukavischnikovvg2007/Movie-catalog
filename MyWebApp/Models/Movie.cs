using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models;

public class Movie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название фильма")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Range(1888, 2100, ErrorMessage = "Год должен быть от 1888 до 2100")]
    public int Year { get; set; }

    [Range(0, 10, ErrorMessage = "Рейтинг должен быть от 0 до 10")]
    public double Rating { get; set; }

    public int? GenreId { get; set; }
    public Genre? Genre { get; set; }

    public int? DirectorId { get; set; }
    public Director? Director { get; set; }

    public int? StudioId { get; set; }
    public Studio? Studio { get; set; }

    public int? ActorId { get; set; }
    public Actor? Actor { get; set; }

    // Владелец фильма (ID пользователя из AspNetUsers)
    public string? OwnerId { get; set; }
}
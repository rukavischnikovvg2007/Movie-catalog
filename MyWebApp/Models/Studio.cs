using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models;

public class Studio
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    public List<Movie> Movies { get; set; } = new();
}
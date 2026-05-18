using System.ComponentModel.DataAnnotations;

namespace TouristGuide.Models;

public class City
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = "";

    public string Region { get; set; } = "";
    public int Population { get; set; }
    public string History { get; set; } = "";
    public string? CoatOfArmsUrl { get; set; }
    public string? PhotoUrl { get; set; }

    public ICollection<Attraction> Attractions { get; set; } = new List<Attraction>();
}

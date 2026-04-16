using System.ComponentModel.DataAnnotations;

namespace Mission06_Foote.Models;

public class Rating
{
    [Key]
    public int RatingId { get; set; }

    [Required]
    [StringLength(10)]
    public string RatingName { get; set; } = string.Empty;

    // Navigation
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}

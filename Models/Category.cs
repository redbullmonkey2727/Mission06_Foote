using System.ComponentModel.DataAnnotations;

namespace Mission06_Foote.Models;

public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(50)]
    public string CategoryName { get; set; } = string.Empty;

    // Navigation
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}

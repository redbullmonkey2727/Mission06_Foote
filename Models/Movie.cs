using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission06_Foote.Models;

public class Movie
{
    [Key]
    public int MovieId { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year is required.")]
    [StringLength(20)]
    public string Year { get; set; } = string.Empty;

    [Required(ErrorMessage = "Director is required.")]
    [StringLength(200)]
    public string Director { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a rating.")]
    [Display(Name = "Rating")]
    public int RatingId { get; set; }

    // Not required
    public bool Edited { get; set; }

    [StringLength(100)]
    [Display(Name = "Lent To")]
    public string? LentTo { get; set; }

    [StringLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
    public string? Notes { get; set; }

    // Navigation properties
    [ForeignKey(nameof(CategoryId))]
    public Category? Category { get; set; }

    [ForeignKey(nameof(RatingId))]
    public Rating? Rating { get; set; }
}

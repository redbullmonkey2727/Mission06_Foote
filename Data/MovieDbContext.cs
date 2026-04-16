using Microsoft.EntityFrameworkCore;
using Mission06_Foote.Models;

namespace Mission06_Foote.Data;

public class MovieDbContext : DbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Rating> Ratings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed Categories (from Joel's spreadsheet)
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Action/Adventure" },
            new Category { CategoryId = 2, CategoryName = "Comedy" },
            new Category { CategoryId = 3, CategoryName = "Drama" },
            new Category { CategoryId = 4, CategoryName = "Family" },
            new Category { CategoryId = 5, CategoryName = "Horror/Suspense" },
            new Category { CategoryId = 6, CategoryName = "Miscellaneous" },
            new Category { CategoryId = 7, CategoryName = "Television" },
            new Category { CategoryId = 8, CategoryName = "VHS" }
        );

        // Seed Ratings (per assignment spec: G, PG, PG-13, R)
        modelBuilder.Entity<Rating>().HasData(
            new Rating { RatingId = 1, RatingName = "G" },
            new Rating { RatingId = 2, RatingName = "PG" },
            new Rating { RatingId = 3, RatingName = "PG-13" },
            new Rating { RatingId = 4, RatingName = "R" }
        );

        // Seed three favorite movies
        modelBuilder.Entity<Movie>().HasData(
            new Movie
            {
                MovieId = 1,
                CategoryId = 3, // Drama
                Title = "The Shawshank Redemption",
                Year = "1994",
                Director = "Frank Darabont",
                RatingId = 4, // R
                Edited = false,
                LentTo = null,
                Notes = "Plex"
            },
            new Movie
            {
                MovieId = 2,
                CategoryId = 1, // Action/Adventure
                Title = "Raiders of the Lost Ark",
                Year = "1981",
                Director = "Steven Spielberg",
                RatingId = 3, // PG-13 (close enough)
                Edited = false,
                LentTo = null,
                Notes = "Classic"
            },
            new Movie
            {
                MovieId = 3,
                CategoryId = 2, // Comedy
                Title = "The Princess Bride",
                Year = "1987",
                Director = "Rob Reiner",
                RatingId = 2, // PG
                Edited = false,
                LentTo = null,
                Notes = "Inconceivable!"
            }
        );
    }
}

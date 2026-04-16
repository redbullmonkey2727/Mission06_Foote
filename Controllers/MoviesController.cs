using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission06_Foote.Data;
using Mission06_Foote.Models;

namespace Mission06_Foote.Controllers;

public class MoviesController : Controller
{
    private readonly MovieDbContext _context;

    public MoviesController(MovieDbContext context)
    {
        _context = context;
    }

    // GET: /Movies/Add
    [HttpGet]
    public IActionResult Add()
    {
        PopulateDropdowns();
        return View(new Movie());
    }

    // POST: /Movies/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(List));
        }

        // Validation failed — repopulate dropdowns and redisplay form
        PopulateDropdowns();
        return View(movie);
    }

    // GET: /Movies/List — helpful so you can actually see what you've added
    public async Task<IActionResult> List()
    {
        var movies = await _context.Movies
            .Include(m => m.Category)
            .Include(m => m.Rating)
            .OrderBy(m => m.Title)
            .ToListAsync();
        return View(movies);
    }

    private void PopulateDropdowns()
    {
        ViewBag.Categories = new SelectList(
            _context.Categories.OrderBy(c => c.CategoryName),
            nameof(Category.CategoryId),
            nameof(Category.CategoryName));

        ViewBag.Ratings = new SelectList(
            _context.Ratings.OrderBy(r => r.RatingId),
            nameof(Rating.RatingId),
            nameof(Rating.RatingName));
    }
}

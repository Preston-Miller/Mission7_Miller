using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MissionAssignment6.Models.Scaffolded;
using MissionAssignment6.ViewModels;

namespace MissionAssignment6.Controllers;

public class MoviesController : Controller
{
    private readonly JoelHiltonContext _context;

    public MoviesController(JoelHiltonContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies
            .Include(m => m.Category)
            .OrderBy(m => m.Title)
            .ToListAsync();

        return View(movies);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _context.Movies.FirstOrDefaultAsync(m => m.MovieId == id);
        if (movie is null)
        {
            return NotFound();
        }

        await PopulateCategoriesAsync(movie.CategoryId);

        var model = new MovieFormViewModel
        {
            MovieId = movie.MovieId,
            CategoryId = movie.CategoryId,
            Title = movie.Title,
            Year = movie.Year,
            Director = movie.Director,
            Rating = movie.Rating,
            Edited = movie.Edited == 1,
            LentTo = movie.LentTo,
            CopiedToPlex = movie.CopiedToPlex == 1,
            Notes = movie.Notes,
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MovieFormViewModel model)
    {
        if (id != model.MovieId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var movie = await _context.Movies.FirstOrDefaultAsync(m => m.MovieId == id);
        if (movie is null)
        {
            return NotFound();
        }

        movie.CategoryId = model.CategoryId;
        movie.Title = model.Title!.Trim();
        movie.Year = model.Year!.Value;
        movie.Director = model.Director?.Trim();
        movie.Rating = model.Rating?.Trim();
        movie.Edited = model.Edited!.Value ? 1 : 0;
        movie.LentTo = model.LentTo?.Trim();
        movie.CopiedToPlex = model.CopiedToPlex!.Value ? 1 : 0;
        movie.Notes = model.Notes?.Trim();

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.MovieId == id);

        if (movie is null)
        {
            return NotFound();
        }

        return View(movie);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FirstOrDefaultAsync(m => m.MovieId == id);
        if (movie is null)
        {
            return NotFound();
        }

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesAsync(int? selectedCategoryId)
    {
        var categories = await _context.Categories
            .OrderBy(c => c.CategoryName)
            .ToListAsync();

        ViewBag.Categories = new SelectList(
            categories,
            nameof(Category.CategoryId),
            nameof(Category.CategoryName),
            selectedCategoryId);
    }
}


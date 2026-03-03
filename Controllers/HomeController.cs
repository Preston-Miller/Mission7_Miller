using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MissionAssignment6.Models.Scaffolded;
using MissionAssignment6.ViewModels;

namespace MissionAssignment6.Controllers;

public class HomeController : Controller
{
    private readonly JoelHiltonContext _context;

    public HomeController(JoelHiltonContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetToKnow()
    {
        return View();
    }
    
    [HttpGet]
    public async Task<IActionResult> MovieEntry()
    {
        await PopulateCategoriesAsync(selectedCategoryId: null);

        var model = new MovieFormViewModel();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MovieEntry(MovieFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var movie = new Movie
        {
            CategoryId = model.CategoryId,
            Title = model.Title!.Trim(),
            Year = model.Year!.Value,
            Director = model.Director?.Trim(),
            Rating = model.Rating?.Trim(),
            Edited = model.Edited!.Value ? 1 : 0,
            LentTo = model.LentTo?.Trim(),
            CopiedToPlex = model.CopiedToPlex!.Value ? 1 : 0,
            Notes = model.Notes?.Trim(),
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        return View("Confirmation");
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
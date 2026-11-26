using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class CategoryController : Controller
{
    private readonly PortfolioContext _context;

    public CategoryController(PortfolioContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult CategoryList()
    {
        var categories = _context.Categories.Include(c => c.Projects).ToList();

        return View(categories);
    }

    [HttpGet]
    public IActionResult CreateCategory()
    {
        ViewBag.Projects = _context.Projects.ToList();

        return View();
    }

    [HttpPost]
    public IActionResult CreateCategory(Category category, List<int> selectedIds)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Projects = _context.Projects.ToList();
            ViewBag.SelectedProjectIds = selectedIds;
            return View(category);
        }

        var selectedProjects = _context.Projects.Where(p => selectedIds.Contains(p.ProjectId)).ToList();
        category.Projects = selectedProjects;

        _context.Categories.Add(category);
        _context.SaveChanges();

        return RedirectToAction("CategoryList");
    }

    [HttpGet]
    public IActionResult UpdateCategory(int id)
    {
        var category = _context.Categories.Include(c => c.Projects).FirstOrDefault(c => c.CategoryId == id);

        if (category == null)
            return NotFound();

        ViewBag.SelectedProjectIds = category.Projects.Select(p => p.ProjectId).ToList();
        ViewBag.Projects = _context.Projects.ToList();

        return View(category);
    }

    [HttpPost]
    public IActionResult UpdateCategory(Category category, List<int> selectedIds)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Projects = _context.Projects.ToList();
            ViewBag.SelectedProjectIds = selectedIds;
            return View(category);
        }

        var existing = _context.Categories
        .Include(c => c.Projects)
        .FirstOrDefault(c => c.CategoryId == category.CategoryId);

        if (existing == null)
            return NotFound();

        existing.CategoryName = category.CategoryName;

        var selectedProjects = _context.Projects
            .Where(p => selectedIds.Contains(p.ProjectId))
            .ToList();

        existing.Projects.Clear();
        foreach (var p in selectedProjects)
            existing.Projects.Add(p);

        _context.SaveChanges();

        return RedirectToAction("CategoryList");
    }

    public IActionResult DeleteCategory(int id)
    {
        var category = _context.Categories.Find(id);

        if (category == null)
            return NotFound();

        _context.Categories.Remove(category);
        _context.SaveChanges();

        return RedirectToAction("CategoryList");
    }
}

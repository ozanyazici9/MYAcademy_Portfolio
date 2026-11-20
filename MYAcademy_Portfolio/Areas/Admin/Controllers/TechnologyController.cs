using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
public class TechnologyController : Controller
{
    private readonly PortfolioContext _context;

    public TechnologyController(PortfolioContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult TechnologyList()
    {
        var technologies = _context.Technologies.Include(t => t.Skill).ToList();
        return View(technologies);
    }

    [HttpGet]
    public IActionResult CreateTechnology()
    {
        ViewBag.Skills = _context.Skills.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult CreateTechnology(Technology technology)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Skills = _context.Skills.ToList();
            return View(technology);
        }

        _context.Technologies.Add(technology);
        _context.SaveChanges();

        return RedirectToAction("TechnologyList");
    }

    [HttpGet]
    public IActionResult UpdateTechnology(int id)
    {
        var technology = _context.Technologies.Find(id);
        if (technology == null)
        {
            return NotFound();
        }
        ViewBag.Skills = _context.Skills.ToList();
        return View(technology);
    }

    [HttpPost]
    public IActionResult UpdateTechnology(int id, Technology technology)
    {
        if (id != technology.TechnologyId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(technology);
        }

        _context.Technologies.Update(technology);
        _context.SaveChanges();

        return RedirectToAction("TechnologyList");
    }

    public IActionResult DeleteTechnology(int id)
    {
        var technology = _context.Technologies.Find(id);
        if (technology == null)
        {
            return NotFound();
        }
        _context.Technologies.Remove(technology);
        _context.SaveChanges();
        return RedirectToAction("TechnologyList");
    }

    public IActionResult ChangeIsActiveToTrue(int id)
    {
        var technology = _context.Technologies.Find(id);
        if (technology == null)
        {
            return NotFound();
        }
        technology.IsActive = true;
        _context.SaveChanges();
        return RedirectToAction("TechnologyList");
    }

    public IActionResult ChangeIsActiveToFalse(int id)
    {
        var technology = _context.Technologies.Find(id);
        if (technology == null)
        {
            return NotFound();
        }
        technology.IsActive = false;
        _context.SaveChanges();
        return RedirectToAction("TechnologyList");
    }
}

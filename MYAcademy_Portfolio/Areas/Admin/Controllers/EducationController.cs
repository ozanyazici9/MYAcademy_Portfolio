using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class EducationController : Controller
{
    private readonly PortfolioContext _context;

    public EducationController(PortfolioContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult EducationList()
    {
        var educations = _context.Educations.ToList();
        return View(educations);
    }

    [HttpGet]
    public IActionResult CreateEducation()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CreateEducation(Education education)
    {
        if (ModelState.IsValid)
        {
            _context.Educations.Add(education);
            _context.SaveChanges();
            return RedirectToAction("EducationList");
        }
        return View(education);
    }

    [HttpGet]
    public IActionResult UpdateEducation(int id)
    {
        var education = _context.Educations.Find(id);
        if (education == null)
        {
            return NotFound();
        }
        return View(education);
    }

    [HttpPost]
    public IActionResult UpdateEducation(Education education)
    {
        if (ModelState.IsValid)
        {
            _context.Educations.Update(education);
            _context.SaveChanges();
            return RedirectToAction("EducationList");
        }
        return View(education);
    }

    public IActionResult DeleteEducation(int id)
    {
        var education = _context.Educations.Find(id);
        if (education == null)
        {
            return NotFound();
        }
        _context.Educations.Remove(education);
        _context.SaveChanges();
        return RedirectToAction("EducationList");
    }
}

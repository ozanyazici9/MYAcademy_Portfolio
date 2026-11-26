using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ExperienceController : Controller
{
    private readonly PortfolioContext _context;

    public ExperienceController(PortfolioContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult ExperienceList()
    {
        var values = _context.Experiences.Include(e => e.Technologies).Include(e => e.Skills).ToList();
        return View(values);
    }

    [HttpGet]
    public IActionResult CreateExperience()
    {
        ViewBag.Technologies = _context.Technologies.ToList();
        ViewBag.Skills = _context.Skills.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult CreateExperience(Experience experience, List<int> technologyIds, List<int> skillIds)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Technologies = _context.Technologies.ToList();
            ViewBag.Skills = _context.Skills.ToList();
            ViewBag.SelectedTechnologyIds = technologyIds;
            ViewBag.SelectedSkillIds = skillIds;
            return View(experience);
        }

        var selectedTechnologies = _context.Technologies.Where(t => skillIds.Contains(t.SkillId)).ToList();
        var selectedSkills = _context.Skills.Where(s => skillIds.Contains(s.SkillId)).ToList();

        experience.Technologies = selectedTechnologies;
        experience.Skills = selectedSkills;

        _context.Experiences.Add(experience);
        _context.SaveChanges();
        return RedirectToAction("ExperienceList");
    }

    public IActionResult DeleteExperience(int id)
    {
        var entity = _context.Experiences.Find(id);
        _context.Experiences.Remove(entity);
        _context.SaveChanges();
        return RedirectToAction("ExperienceList");
    }

    [HttpGet]
    public IActionResult UpdateExperience(int id)
    {
        if (id == null)
            return NotFound();

        var entity = _context.Experiences.
            Include(e => e.Technologies).
            Include(e => e.Skills).
            FirstOrDefault(e => e.ExperienceId == id);

        ViewBag.Skills = _context.Skills.ToList();
        ViewBag.Technologies = _context.Technologies.ToList();
        return View(entity);
    }

    [HttpPost]
    public IActionResult UpdateExperience(Experience experience, List<int> technologyIds, List<int> skillIds)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Technologies = _context.Technologies.ToList();
            ViewBag.Skills = _context.Skills.ToList();
            ViewBag.SelectedTechnologyIds = technologyIds;
            ViewBag.SelectedSkillIds = skillIds;
            return View(experience);
        }

        _context.Experiences.Update(experience);
        _context.SaveChanges();
        return RedirectToAction("ExperienceList");
    }
}

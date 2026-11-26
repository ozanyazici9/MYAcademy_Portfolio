using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class SkillController : Controller
{
    private readonly PortfolioContext _context;

    public SkillController(PortfolioContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult SkillList()
    {
        var skills = _context.Skills.Include(s => s.Technologies).ToList();
        return View(skills);
    }

    [HttpGet]
    public IActionResult CreateSkill()
    {
        var technologies = _context.Technologies.ToList();
        ViewBag.Technologies = technologies;
        return View();
    }

    [HttpPost]
    public IActionResult CreateSkill(Skill skill, List<int> technologyIds)
    {
        if (!ModelState.IsValid)
        {
            var technologies = _context.Technologies.ToList();
            ViewBag.Technologies = technologies;
            return View(skill);
        }

        var selectedTechnologies = _context.Technologies.Where(t => technologyIds.Contains(t.TechnologyId)).ToList();

        skill.Technologies = selectedTechnologies;

        _context.Skills.Add(skill);
        _context.SaveChanges();
        return RedirectToAction("SkillList");
    }

    public IActionResult DeleteSkill(int id)
    {
        var skill = _context.Skills.Include(s => s.Technologies).FirstOrDefault(s => s.SkillId == id);
        if (skill != null)
        {
            _context.Skills.Remove(skill);
            _context.SaveChanges();
        }
        return RedirectToAction("SkillList");
    }

    [HttpGet]
    public IActionResult UpdateSkill(int id)
    {
        var skill = _context.Skills.Include(s => s.Technologies).FirstOrDefault(s => s.SkillId == id);
        if (skill == null)
        {
            return NotFound();
        }
        var technologies = _context.Technologies.ToList();
        ViewBag.Technologies = technologies;
        ViewBag.SelectedTechnologyIds = skill.Technologies.Select(t => t.TechnologyId).ToList();
        return View(skill);
    }

    [HttpPost]
    public IActionResult UpdateSkill(Skill skill, List<int> technologyIds)
    {
        if (!ModelState.IsValid)
        {
            var technologies = _context.Technologies.ToList();
            ViewBag.Technologies = technologies;
            ViewBag.SelectedTechnologyIds = technologyIds;
            return View(skill);
        }
        var existingSkill = _context.Skills.Include(s => s.Technologies).FirstOrDefault(s => s.SkillId == skill.SkillId);
        if (existingSkill == null)
        {
            return NotFound();
        }
        existingSkill.SkillName = skill.SkillName;
        existingSkill.Description = skill.Description;
        // Update the associated technologies
        existingSkill.Technologies.Clear();
        var selectedTechnologies = _context.Technologies.Where(t => technologyIds.Contains(t.TechnologyId)).ToList();
        existingSkill.Technologies = selectedTechnologies;
        _context.SaveChanges();
        return RedirectToAction("SkillList");
    }
}

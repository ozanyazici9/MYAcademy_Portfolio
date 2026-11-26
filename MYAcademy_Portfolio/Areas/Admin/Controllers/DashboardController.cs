using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Context;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class DashboardController : Controller
{
    private readonly PortfolioContext _context;

    public DashboardController(PortfolioContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.messages = _context.Messages.Take(3).ToList();
        ViewBag.messageCount = _context.Messages.Count();
        ViewBag.messageReadByTrueCount = _context.Messages.Where(m => m.IsRead == true).Count();
        ViewBag.messageReadByFalseCount = _context.Messages.Where(m => m.IsRead == false).Count();

        ViewBag.projectCount = _context.Projects.Count();
        ViewBag.projectIsActiveTrueCount = _context.Projects.Count(p => p.IsActive == true);

        ViewBag.skills = _context.Skills.Include(s => s.Technologies).Take(4).ToList();
        ViewBag.skillCount = _context.Skills.Count();
        ViewBag.skillIsActiveTrueCount = _context.Skills.Count(s => s.IsActive == true);

        ViewBag.experiences = _context.Experiences.Take(3).ToList();
        ViewBag.experienceCount = _context.Experiences.Count();
        ViewBag.experienceLastCompanyName = _context.Experiences.OrderByDescending(e => e.ExperienceId).Select(e => e.CompanyName).FirstOrDefault();

        ViewBag.certificateCount = _context.Certificates.Count();
        ViewBag.certificateEarnedThisYearCount = _context.Certificates.Count(c => c.IssueYear == DateTime.Now.Year);

        ViewBag.lastProjects = _context.Projects.Include(p => p.Technologies).OrderByDescending(p => p.ProjectId).Take(3).ToList();

        ViewBag.lastCertificates = _context.Certificates.OrderByDescending(c => c.IssueYear).Take(4).ToList();

        ViewBag.topTechnologies = _context.Technologies.OrderByDescending(t => t.Percentage).Take(4).ToList();

        ViewBag.educations = _context.Educations.OrderByDescending(e => e.EducationId).Take(4).ToList();

        return View();
    }
}

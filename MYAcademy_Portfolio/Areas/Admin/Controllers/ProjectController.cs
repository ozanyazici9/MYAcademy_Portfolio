using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Areas.Admin.Models;
using MYAcademy_Portfolio.Areas.Admin.Services.Interfaces;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ProjectController : Controller
{
    private readonly PortfolioContext _context;
    private readonly IImageStorageService _images;

    public ProjectController(PortfolioContext context, IImageStorageService images)
    {
        _context = context;
        _images = images;
    }

    [HttpGet]
    public IActionResult ProjectList()
    {
        var values = _context.Projects.Include(p => p.Category).Include(p => p.Technologies).ToList();
        return View(values);
    }

    [HttpGet]
    public IActionResult CreateProject()
    {
        ViewBag.Categories = _context.Categories.ToList();
        ViewBag.Technologies = _context.Technologies.ToList();

        return View(new ProjectViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> CreateProject(ProjectViewModel projectVm, List<int> technologyIds)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Technologies = _context.Technologies.ToList();
            ViewBag.SelectedTechnologyIds = technologyIds;
            return View(projectVm);
        }

        var result = await _images.SaveAsync(projectVm.ImageFile, "img/project");
        if (!result.Success)
        {
            ModelState.AddModelError("File", result.Error!);
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Technologies = _context.Technologies.ToList();
            ViewBag.SelectedTechnologyIds = technologyIds;
            return View(projectVm);
        }

        var file = projectVm.ImageFile;

        var selectedTechnologies = _context.Technologies.Where(t => technologyIds.Contains(t.TechnologyId)).ToList();

        _context.Projects.Add(new Project
        {
            ProjectName = projectVm.ProjectName,
            OriginalImageFileName = Path.GetFileName(file.FileName),
            StoredImageFileName = result.StoredFileName!,
            Description = projectVm.Description,
            GithubUrl = projectVm.GithubUrl,
            LiveDemoUrl = projectVm.LiveDemoUrl,
            CategoryId = projectVm.CategoryId,
            Technologies = selectedTechnologies,
            IsActive = projectVm.IsActive,
        });

        _context.SaveChanges();

        return RedirectToAction("ProjectList");
    }

    [HttpGet]
    public IActionResult UpdateProject(int id)
    {
        var project = _context.Projects.Include(p => p.Category).Include(p => p.Technologies).FirstOrDefault(p => p.ProjectId == id);

        var projectVm = new ProjectViewModel
        {
            ProjectId = project.ProjectId,
            ProjectName = project.ProjectName,
            Description = project.Description,
            GithubUrl = project.GithubUrl,
            LiveDemoUrl = project.LiveDemoUrl,
            CategoryId = project.CategoryId,
            IsActive = project.IsActive,
            StoredImageFileName = project.StoredImageFileName,
        };

        ViewBag.Categories = _context.Categories.ToList();
        ViewBag.Technologies = _context.Technologies.ToList();
        ViewBag.SelectedTechnologyIds = project.Technologies.Select(t => t.TechnologyId).ToList();

        return View(projectVm);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProject(ProjectViewModel projectVm, List<int> technologyIds)
    {
        technologyIds ??= new List<int>();

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Technologies = _context.Technologies.ToList();
            ViewBag.SelectedTechnologyIds = technologyIds;
            return View(projectVm);
        }

        var existing = _context.Projects
            .Include(p => p.Technologies)
            .FirstOrDefault(p => p.ProjectId == projectVm.ProjectId);

        if (existing == null) return NotFound();

        // Yeni görsel seçildiyse kaydet, eskisini sil
        if (projectVm.ImageFile is not null)
        {
            var result = await _images.SaveAsync(projectVm.ImageFile, "img/project");
            if (!result.Success)
            {
                ModelState.AddModelError(nameof(projectVm.ImageFile), result.Error!);
                ViewBag.Categories = _context.Categories.ToList();
                ViewBag.Technologies = _context.Technologies.ToList();
                ViewBag.SelectedTechnologyIds = technologyIds;
                return View(projectVm);
            }

            _images.Delete("img/project", existing.StoredImageFileName);

            existing.OriginalImageFileName = Path.GetFileName(projectVm.ImageFile.FileName);
            existing.StoredImageFileName = result.StoredFileName!;
        }

        existing.ProjectName = projectVm.ProjectName;
        existing.CategoryId = projectVm.CategoryId;
        existing.GithubUrl = projectVm.GithubUrl;
        existing.LiveDemoUrl = projectVm.LiveDemoUrl;
        existing.IsActive = projectVm.IsActive;
        existing.Description = projectVm.Description;

        var selected = _context.Technologies
            .Where(t => technologyIds.Contains(t.TechnologyId))
            .ToList();

        existing.Technologies.Clear();
        foreach (var tech in selected)
        {
            existing.Technologies.Add(tech);
        }

        _context.SaveChanges();
        return RedirectToAction("ProjectList");
    }

    public async Task<IActionResult> DeleteProject(int id)
    {
        var project = await _context.Projects.FindAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        var storedName = project.StoredImageFileName;

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        // DB'den silindikten sonra fiziksel dosyayı sil
        if (!string.IsNullOrEmpty(storedName))
        {
            _images.Delete("img/project", storedName);
        }

        return RedirectToAction("ProjectList");
    }
}
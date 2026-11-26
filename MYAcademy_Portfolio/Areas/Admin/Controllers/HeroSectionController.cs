using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Areas.Admin.Models;
using MYAcademy_Portfolio.Areas.Admin.Services.Interfaces;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Context.ContextExtensions;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class HeroSectionController : Controller
{
    private readonly PortfolioContext _context;
    private readonly IImageStorageService _images;
    private const string HeroFolder = "img/hero";

    public HeroSectionController(PortfolioContext context, IImageStorageService images)
    {
        _context = context;
        _images = images;
    }

    [HttpGet]
    public IActionResult HeroSectionList()
    {
        var values = _context.HeroSections.ToList();

        return View(values);
    }

    [HttpGet]
    public IActionResult CreateHeroSection()
    {
        return View(new HeroSectionViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> CreateHeroSection(HeroSectionViewModel vm)
    {
        // Create'te görsel zorunlu
        if (vm.ImageFile is null)
            ModelState.AddModelError(nameof(vm.ImageFile), "Görsel boş bırakılamaz.");

        if (!ModelState.IsValid)
            return View(vm);

        var result = await _images.SaveAsync(vm.ImageFile!, HeroFolder);
        if (!result.Success)
        {
            ModelState.AddModelError(nameof(vm.ImageFile), result.Error!);
            return View(vm);
        }

        var entity = new HeroSection
        {
            Title = vm.Title,
            SubTitle = vm.SubTitle,
            Description = vm.Description,
            OriginalImageFileName = Path.GetFileName(vm.ImageFile!.FileName),
            StoredImageFileName = result.StoredFileName!,
            IsActive = vm.IsActive
        };

        _context.HeroSections.Add(entity);
        await _context.SaveChangesAsync();

        _context.SetSingleActive(entity, a => a.HeroSectionId != entity.HeroSectionId);
        return RedirectToAction("HeroSectionList");
    }

    [HttpGet]
    public async Task<IActionResult> UpdateHeroSection(int id)
    {
        var entity = await _context.HeroSections.FindAsync(id);
        if (entity is null) return NotFound();

        var vm = new HeroSectionViewModel
        {
            HeroSectionId = entity.HeroSectionId,
            Title = entity.Title,
            SubTitle = entity.SubTitle,
            Description = entity.Description,
            StoredImageFileName = entity.StoredImageFileName,
            IsActive = entity.IsActive
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateHeroSection(HeroSectionViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var entity = await _context.HeroSections.FindAsync(vm.HeroSectionId);
        if (entity is null) return NotFound();

        // Yeni görsel seçildiyse kaydet, eskisini sil
        if (vm.ImageFile is not null)
        {
            var result = await _images.SaveAsync(vm.ImageFile, HeroFolder);
            if (!result.Success)
            {
                ModelState.AddModelError(nameof(vm.ImageFile), result.Error!);
                return View(vm);
            }

            if (!string.IsNullOrEmpty(entity.StoredImageFileName))
                _images.Delete(HeroFolder, entity.StoredImageFileName);

            entity.OriginalImageFileName = Path.GetFileName(vm.ImageFile.FileName);
            entity.StoredImageFileName = result.StoredFileName!;
        }

        entity.Title = vm.Title;
        entity.SubTitle = vm.SubTitle;
        entity.Description = vm.Description;
        entity.IsActive = vm.IsActive;

        await _context.SaveChangesAsync();

        _context.SetSingleActive(entity, a => a.HeroSectionId != entity.HeroSectionId);
        return RedirectToAction("HeroSectionList");
    }

    public async Task<IActionResult> DeleteHeroSection(int id)
    {
        var entity = await _context.HeroSections.FindAsync(id);
        if (entity is null) return NotFound();

        var storedName = entity.StoredImageFileName;

        _context.HeroSections.Remove(entity);
        await _context.SaveChangesAsync();

        if (!string.IsNullOrEmpty(storedName))
            _images.Delete(HeroFolder, storedName);

        return RedirectToAction("HeroSectionList");
    }

    public IActionResult SetSingleActiveFromlist(int id, string returnUrl)
    {
        var heroSection = _context.HeroSections.Find(id);

        if (heroSection == null)
            return NotFound();

        if (!heroSection.IsActive)
        {
            heroSection.IsActive = true;
            _context.Update(heroSection);
            _context.SaveChanges();
        }

        _context.SetSingleActive(heroSection, h => h.HeroSectionId != heroSection.HeroSectionId);

        return LocalRedirect(returnUrl);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Areas.Admin.Models;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Context.ContextExtensions;
using MYAcademy_Portfolio.Entities;
using System.Text;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ResumeController : Controller
{
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
    private readonly PortfolioContext _context;
    private readonly IWebHostEnvironment _env;

    public ResumeController(PortfolioContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> ResumeList()
    {
        var list = await _context.Resumes
            .OrderByDescending(x => x.UploadedAt)
            .ToListAsync();
        return View(list);
    }

    [HttpGet]
    public IActionResult Upload() => View(new ResumeUploadViewModel());

    [HttpPost]
    public async Task<IActionResult> Upload(ResumeUploadViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var file = model.File;

        if (file.Length == 0 || file.Length > MaxFileSize)
        {
            ModelState.AddModelError("File", "Dosya boş olamaz ve en fazla 5 MB olabilir.");
            return View(model);
        }

        if (!await IsValidPdfAsync(file))
        {
            ModelState.AddModelError("File", "Sadece geçerli bir PDF dosyası yükleyebilirsiniz.");
            return View(model);
        }

        var folder = Path.Combine(_env.WebRootPath, "cv");
        Directory.CreateDirectory(folder);

        var storedName = $"{Guid.NewGuid():N}.pdf";
        var fullPath = Path.Combine(folder, storedName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        if (model.MakeActive)
        {
            await _context.Resumes
                .Where(x => x.IsActive)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, false));
        }

        _context.Resumes.Add(new Resume
        {
            OriginalFileName = Path.GetFileName(file.FileName),
            StoredFileName = storedName,
            // Hiç CV yoksa ilk yüklenen otomatik aktif olsun
            IsActive = model.MakeActive || !await _context.Resumes.AnyAsync(),
            UploadedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(ResumeList));
    }

    public IActionResult SetSingleActiveFromlist(int id, string returnUrl)
    {
        var resume = _context.Resumes.Find(id);

        if (resume == null)
            return NotFound();

        if (!resume.IsActive)
        {
            resume.IsActive = true;
            _context.Update(resume);
            _context.SaveChanges();
        }

        _context.SetSingleActive(resume, r => r.Id != resume.Id);

        return LocalRedirect(returnUrl);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var resume = await _context.Resumes.FindAsync(id);
        if (resume == null) return NotFound();

        var path = Path.Combine(_env.WebRootPath, "cv", resume.StoredFileName);
        if (System.IO.File.Exists(path))
            System.IO.File.Delete(path);

        _context.Resumes.Remove(resume);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // Uzantı + ContentType + dosyanın ilk baytları (%PDF-)
    private static async Task<bool> IsValidPdfAsync(IFormFile file)
    {
        if (!string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
            return false;

        if (file.ContentType != "application/pdf")
            return false;

        var header = new byte[5];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(header.AsMemory(0, 5));

        return read == 5 && Encoding.ASCII.GetString(header) == "%PDF-";
    }
}
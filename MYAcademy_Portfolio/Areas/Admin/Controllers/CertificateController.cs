using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class CertificateController : Controller
{
    private readonly PortfolioContext _context;

    public CertificateController(PortfolioContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult CertificateList()
    {
        var certificates = _context.Certificates.ToList();
        return View(certificates);
    }

    [HttpGet]
    public IActionResult CreateCertificate()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CreateCertificate(Certificate certificate)
    {
        if (!ModelState.IsValid)
        {
            return View(certificate);
        }
        _context.Certificates.Add(certificate);
        _context.SaveChanges();
        return RedirectToAction("CertificateList");
    }

    [HttpGet]
    public IActionResult UpdateCertificate(int id)
    {
        var certificate = _context.Certificates.Find(id);
        if (certificate == null)
        {
            return NotFound();
        }
        return View(certificate);
    }

    [HttpPost]
    public IActionResult UpdateCertificate(Certificate certificate)
    {
        if (!ModelState.IsValid)
        {
            return View(certificate);
        }
        _context.Certificates.Update(certificate);
        _context.SaveChanges();
        return RedirectToAction("CertificateList");
    }

    public IActionResult DeleteCertificate(int id)
    {
        var certificate = _context.Certificates.Find(id);
        if (certificate == null)
        {
            return NotFound();
        }
        _context.Certificates.Remove(certificate);
        _context.SaveChanges();
        return RedirectToAction("CertificateList");
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Models;
using System.Diagnostics;

namespace MYAcademy_Portfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _env;

        public HomeController(PortfolioContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async Task<IActionResult> DownloadCv()
        {
            var cv = await _context.Resumes.FirstOrDefaultAsync(x => x.IsActive);
            if (cv == null) return NotFound();

            var path = Path.Combine(_env.WebRootPath, "cv", cv.StoredFileName);
            if (!System.IO.File.Exists(path)) return NotFound();

            return PhysicalFile(path, "application/pdf", cv.OriginalFileName);
        }
    }
}

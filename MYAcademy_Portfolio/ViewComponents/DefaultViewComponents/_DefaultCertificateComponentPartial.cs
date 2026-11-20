using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;

namespace MYAcademy_Portfolio.ViewComponents.DefaultViewComponents;

public class _DefaultCertificateComponentPartial : ViewComponent
{
    private readonly PortfolioContext _context;

    public _DefaultCertificateComponentPartial(PortfolioContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var certificates = _context.Certificates.Where(x => x.IsActive).ToList();
        return View(certificates);
    }
}

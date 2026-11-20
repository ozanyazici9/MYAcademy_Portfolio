using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;

namespace MYAcademy_Portfolio.ViewComponents.DefaultViewComponents;

public class _DefaultMarqueeComponentPartial : ViewComponent
{
    private readonly PortfolioContext _context;

    public _DefaultMarqueeComponentPartial(PortfolioContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var technologies = _context.Technologies.Where(t => t.IsActive).ToList();
        return View(technologies);
    }
}

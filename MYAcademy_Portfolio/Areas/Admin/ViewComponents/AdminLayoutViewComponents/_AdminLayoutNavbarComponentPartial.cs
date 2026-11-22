using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;

namespace MYAcademy_Portfolio.Areas.Admin.ViewComponents.AdminLayoutViewComponents;

public class _AdminLayoutNavbarComponentPartial : ViewComponent
{
    private readonly PortfolioContext _context;

    public _AdminLayoutNavbarComponentPartial(PortfolioContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var unReadMessageCount = _context.Messages.Count(m => !m.IsRead);
        return View(unReadMessageCount);
    }
}

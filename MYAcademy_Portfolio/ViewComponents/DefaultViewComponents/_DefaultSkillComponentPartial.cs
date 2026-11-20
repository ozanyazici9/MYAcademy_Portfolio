using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Context;

namespace MYAcademy_Portfolio.ViewComponents.DefaultViewComponents;

public class _DefaultSkillComponentPartial : ViewComponent
{
    private readonly PortfolioContext _context;

    public _DefaultSkillComponentPartial(PortfolioContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var skills = _context.Skills.Where(x => x.IsActive).Include(s => s.Technologies).ToList();
        return View(skills);
    }
}

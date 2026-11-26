using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Context.ContextExtensions;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class CommonController : Controller
{
    private readonly PortfolioContext _context;

    public CommonController(PortfolioContext context)
    {
        _context = context;
    }

    public IActionResult ChangeIsActiveState(int id, string entity, string returnUrl)
    {
        var entityType = Type.GetType(entity);

        if (entityType == null)
            return NotFound();

        var result = _context.ChangeIsActiveState(id, entityType);

        if (!result)
            return NotFound();

        return LocalRedirect(returnUrl);
    }
}

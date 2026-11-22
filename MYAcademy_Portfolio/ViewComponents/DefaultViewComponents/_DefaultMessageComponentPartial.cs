using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.ViewComponents.DefaultViewComponents;

public class _DefaultMessageComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View(new Message());
    }
}

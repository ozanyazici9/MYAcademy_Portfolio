using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;

namespace MYAcademy_Portfolio.Areas.Admin.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly PortfolioContext _context;

        public _AdminLayoutSidebarComponentPartial(PortfolioContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var unReadMessagesCount = _context.Messages.Count(m => !m.IsRead);
            return View(unReadMessagesCount);
        }
    }
}
//_AdminLayoutSidebarComponentPartial sınıfı bir viewcomponent bu sınıf otomatik olarak
//views / shared / components / _AdminLayoutSidebarComponentPartial / default.cshtml i bulup onu döndürüyor.
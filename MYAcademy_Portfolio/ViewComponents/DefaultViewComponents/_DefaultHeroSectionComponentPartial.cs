using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;

namespace MYAcademy_Portfolio.ViewComponents.DefaultViewComponents
{
    public class _DefaultHeroSectionComponentPartial : ViewComponent
    {
        private readonly PortfolioContext _context;

        public _DefaultHeroSectionComponentPartial(PortfolioContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.HeroSections.Where(x => x.IsActive).FirstOrDefault();
            ViewBag.Title = values.Title;
            ViewBag.Subtitle = values.SubTitle;
            ViewBag.Description = values.Description;
            ViewBag.StoredImageFileName = values.StoredImageFileName;

            var contact = _context.Contacts.FirstOrDefault();
            return View(contact);
        }
    }

}

using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Controllers;

public class MessageController : Controller
{
    private readonly PortfolioContext _context;

    public MessageController(PortfolioContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult SendMessage(Message message)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Lütfen formdaki alanları kontrol edip tekrar deneyin.";
            return RedirectToAction("Index", "Default", null, "contactForm");
        }

        message.SendDate = DateTime.Now;
        message.IsRead = false;

        _context.Messages.Add(message);
        _context.SaveChanges();

        TempData["Success"] = "Mesajınız başarıyla iletildi! Teşekkür ederiz.";
        return RedirectToAction("Index", "Default", null, "contactForm");
    }
}

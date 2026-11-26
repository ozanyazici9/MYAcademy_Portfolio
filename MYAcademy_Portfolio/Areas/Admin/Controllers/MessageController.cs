using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Areas.Admin.Models;
using MYAcademy_Portfolio.Context;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class MessageController : Controller
{
    private readonly PortfolioContext _context;

    public MessageController(PortfolioContext context)
    {
        _context = context;
    }

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult MessageList(string? search, string sortOrder = "date_desc")
    {
        var query = _context.Messages.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(m => m.NameSurname.Contains(search) || m.Subject.Contains(search));
        }

        query = sortOrder == "date_asc"
            ? query.OrderBy(m => m.SendDate)
            : query.OrderByDescending(m => m.SendDate);

        var vm = new MessageListViewModel
        {
            Messages = query.ToList(),
            Search = search,
            SortOrder = sortOrder,
            UnreadCount = _context.Messages.Count(m => !m.IsRead), // filtreden bağımsız toplam
            TotalCount = _context.Messages.Count()
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> MessageDetail(int id)
    {
        var message = await _context.Messages.FindAsync(id);
        if (message == null) return NotFound();

        if (!message.IsRead)
        {
            message.IsRead = true;
            _context.Messages.Update(message);
            await _context.SaveChangesAsync();
        }

        return Json(new
        {
            message.NameSurname,
            message.Email,
            message.Subject,
            SendDate = message.SendDate.ToString("dd.MM.yyyy HH:mm"),
            message.MessageDetail
        });
    }

    public IActionResult ChangeIsReadToTrue(int id)
    {
        var value = _context.Messages.Find(id);
        value.IsRead = true;
        _context.Messages.Update(value);
        _context.SaveChanges();
        return RedirectToAction("MessageList");
    }

    public IActionResult ChangeIsReadToFalse(int id)
    {
        var value = _context.Messages.Find(id);
        value.IsRead = false;
        _context.Messages.Update(value);
        _context.SaveChanges();
        return RedirectToAction("MessageList");
    }

}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Context.ContextExtensions;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ContactController : Controller
{
    private readonly PortfolioContext _context;

    public ContactController(PortfolioContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult ContactList()
    {
        var contacts = _context.Contacts.ToList();
        return View(contacts);
    }

    [HttpGet]
    public IActionResult CreateContact()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CreateContact(Contact contact)
    {
        if (!ModelState.IsValid)
        {
            return View(contact);
        }

        _context.Contacts.Add(contact);
        _context.SaveChanges();

        _context.SetSingleActive(contact, a => a.ContactId != contact.ContactId);

        return RedirectToAction("ContactList");
    }

    [HttpGet]
    public IActionResult UpdateContact(int id)
    {
        var contact = _context.Contacts.Find(id);

        if (contact == null)
        {
            return NotFound();
        }

        return View(contact);
    }

    [HttpPost]
    public IActionResult UpdateContact(int id, Contact contact)
    {
        if (id != contact.ContactId)
            return NotFound();

        if (!ModelState.IsValid)
        {
            return View(contact);
        }

        _context.Contacts.Update(contact);
        _context.SaveChanges();

        _context.SetSingleActive(contact, a => a.ContactId != contact.ContactId);

        return RedirectToAction("ContactList");
    }

    public IActionResult DeleteContact(int id)
    {
        var contact = _context.Contacts.Find(id);

        if (contact == null)
            return NotFound();

        _context.Contacts.Remove(contact);
        _context.SaveChanges();

        return RedirectToAction("ContactList");
    }

    public IActionResult SetSingleActiveFromlist(int id, string returnUrl)
    {
        var contact = _context.Contacts.Find(id);

        if (contact == null)
            return NotFound();

        if (!contact.IsActive)
        {
            contact.IsActive = true;
            _context.Update(contact);
            _context.SaveChanges();
        }

        _context.SetSingleActive(contact, c => c.ContactId != contact.ContactId);

        return LocalRedirect(returnUrl);
    }
}

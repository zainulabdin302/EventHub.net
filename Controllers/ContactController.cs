using EventHub.MVC.Models;
using EventHub.MVC.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.MVC.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _db;

        public ContactController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Contact
        public IActionResult Index()
        {
            return View(new ContactViewModel());
        }

        // POST: /Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var message = new ContactMessage
            {
                Id = Guid.NewGuid().ToString(),
                Name = model.Name,
                Email = model.Email,
                Subject = model.Subject,
                Message = model.Message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.ContactMessages.Add(message);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Your message has been sent! We'll get back to you soon.";
            return RedirectToAction(nameof(Index));
        }
    }
}

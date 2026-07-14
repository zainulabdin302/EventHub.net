using EventHub.MVC.Models;
using EventHub.MVC.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventHub.MVC.Controllers
{
    public class EventsController : Controller
    {
        private readonly AppDbContext _db;

        public EventsController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Events
        public async Task<IActionResult> Index(string? search, string? category)
        {
            var query = _db.Events.Include(e => e.User).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                query = query.Where(e =>
                    e.Title.ToLower().Contains(s) ||
                    e.Description.ToLower().Contains(s) ||
                    e.Location.ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "all")
                query = query.Where(e => e.Category == category);

            var events = await query.OrderByDescending(e => e.CreatedAt).ToListAsync();

            ViewBag.Search = search;
            ViewBag.Category = category ?? "all";
            ViewBag.CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return View(events);
        }

        // GET: /Events/Create
        [Authorize]
        public IActionResult Create()
        {
            return View(new EventViewModel());
        }

        // POST: /Events/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var ev = new Event
            {
                Id = Guid.NewGuid().ToString(),
                Title = model.Title,
                Description = model.Description,
                Date = model.Date.ToUniversalTime(),
                Location = model.Location,
                Category = model.Category,
                Status = model.Date < DateTime.UtcNow ? "past" : "upcoming",
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.Events.Add(ev);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Event created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Events/Edit/{id}
        [Authorize]
        public async Task<IActionResult> Edit(string id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ev.UserId != userId)
            {
                TempData["Error"] = "You can only edit your own events.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new EventViewModel
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Date = ev.Date,
                Location = ev.Location,
                Category = ev.Category,
                Status = ev.Status
            };

            return View(vm);
        }

        // POST: /Events/Edit/{id}
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, EventViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ev.UserId != userId)
            {
                TempData["Error"] = "You can only edit your own events.";
                return RedirectToAction(nameof(Index));
            }

            ev.Title = model.Title;
            ev.Description = model.Description;
            ev.Date = model.Date.ToUniversalTime();
            ev.Location = model.Location;
            ev.Category = model.Category;
            ev.Status = model.Date < DateTime.UtcNow ? "past" : "upcoming";
            ev.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Event updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Events/Details/{id}
        public async Task<IActionResult> Details(string id)
        {
            var ev = await _db.Events.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST: /Events/Delete/{id}
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ev.UserId != userId)
            {
                TempData["Error"] = "You can only delete your own events.";
                return RedirectToAction(nameof(Index));
            }

            _db.Events.Remove(ev);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Event deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}

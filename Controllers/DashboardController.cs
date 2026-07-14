using EventHub.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventHub.MVC.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;

        public DashboardController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Dashboard
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var totalEvents = await _db.Events.CountAsync();
            var totalUsers = await _db.Users.CountAsync();
            var upcomingEvents = await _db.Events.CountAsync(e => e.Status == "upcoming" && e.Date > DateTime.UtcNow);
            var totalMessages = await _db.ContactMessages.CountAsync();
            var myEvents = await _db.Events
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.Date)
                .Take(5)
                .ToListAsync();

            // Category breakdown
            var categoryBreakdown = await _db.Events
                .GroupBy(e => e.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.TotalEvents = totalEvents;
            ViewBag.TotalUsers = totalUsers;
            ViewBag.UpcomingEvents = upcomingEvents;
            ViewBag.TotalMessages = totalMessages;
            ViewBag.MyEvents = myEvents;
            ViewBag.CategoryBreakdown = categoryBreakdown;
            ViewBag.UserName = User.FindFirstValue(ClaimTypes.Name);

            return View();
        }
    }
}

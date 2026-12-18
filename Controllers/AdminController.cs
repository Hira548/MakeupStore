using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MakeupStore.Models;

namespace MakeupStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly MakeupDbContext _context;

        public AdminController(MakeupDbContext context)
        {
            _context = context;
        }

        // Dashboard
        public async Task<IActionResult> Index()
        {
            ViewData["ProductCount"] = await _context.Products.CountAsync();
            ViewData["UserCount"] = await _context.Users.CountAsync();
            ViewData["OrderCount"] = await _context.Orders.CountAsync();
            ViewData["PendingCount"] = await _context.Orders.CountAsync(o => o.Status == "Pending");
            ViewData["Revenue"] = await _context.Orders
                .Where(o => o.Status == "Delivered")
                .SumAsync(o => (decimal?)o.TotalPrice) ?? 0m;

            var latestOrders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();
            return View(latestOrders);
        }

        // Manage products
        public async Task<IActionResult> ManageProducts()
        {
            return View(await _context.Products.OrderBy(p => p.Brand).ThenBy(p => p.Name).ToListAsync());
        }

        // Manage users
        public async Task<IActionResult> ManageUsers()
        {
            return View(await _context.Users.OrderBy(u => u.FullName).ToListAsync());
        }

        // Switch a user between User and Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleRole(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            if (user.UserID.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                TempData["Error"] = "You cannot change your own role.";
                return RedirectToAction(nameof(ManageUsers));
            }

            user.Role = user.Role == "Admin" ? "User" : "Admin";
            await _context.SaveChangesAsync();

            TempData["Message"] = $"{user.FullName} is now {user.Role}.";
            return RedirectToAction(nameof(ManageUsers));
        }

        // Delete a user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            if (user.UserID.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                TempData["Error"] = "You cannot delete your own account.";
                return RedirectToAction(nameof(ManageUsers));
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"{user.FullName} was deleted.";
            return RedirectToAction(nameof(ManageUsers));
        }
    }
}

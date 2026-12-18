using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MakeupStore.Models;

namespace MakeupStore.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly MakeupDbContext _context;

        public static readonly string[] Statuses = { "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled" };

        public OrdersController(MakeupDbContext context)
        {
            _context = context;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        // GET: Orders/Create?productId=3
        [HttpGet]
        public async Task<IActionResult> Create(int? productId)
        {
            if (productId == null) return NotFound();

            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();

            ViewData["Product"] = product;
            return View(new CheckoutViewModel
            {
                ProductID = product.ProductID,
                CustomerName = User.Identity?.Name ?? string.Empty
            });
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CheckoutViewModel model)
        {
            var product = await _context.Products.FindAsync(model.ProductID);
            if (product == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["Product"] = product;
                return View(model);
            }

            var order = new Order
            {
                UserID = CurrentUserId,
                ProductID = product.ProductID,
                ProductTitle = string.IsNullOrWhiteSpace(product.Shade) ? $"{product.Brand} {product.Name}" : $"{product.Brand} {product.Name} - {product.Shade}",
                Quantity = model.Quantity,
                UnitPrice = product.Price,
                TotalPrice = product.Price * model.Quantity,
                CustomerName = model.CustomerName.Trim(),
                Phone = model.Phone.Trim(),
                Address = model.Address.Trim(),
                City = model.City.Trim(),
                Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim(),
                Status = "Pending",
                OrderDate = DateTime.Now
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Your order has been placed successfully!";
            return RedirectToAction(nameof(Details), new { id = order.OrderID });
        }

        // GET: Orders/MyOrders
        public async Task<IActionResult> MyOrders()
        {
            var uid = CurrentUserId;
            var orders = await _context.Orders
                .Where(o => o.UserID == uid)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(orders);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.OrderID == id);
            if (order == null) return NotFound();

            if (!User.IsInRole("Admin") && order.UserID != CurrentUserId) return NotFound();

            return View(order);
        }

        // POST: Orders/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            if (!User.IsInRole("Admin") && order.UserID != CurrentUserId) return NotFound();

            if (order.Status != "Pending")
            {
                TempData["Error"] = "Only pending orders can be cancelled.";
                return RedirectToAction(nameof(Details), new { id });
            }

            order.Status = "Cancelled";
            await _context.SaveChangesAsync();

            TempData["Message"] = "Order cancelled.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Orders/Manage (admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage(string? status)
        {
            var query = _context.Orders.AsQueryable();

            if (!string.IsNullOrEmpty(status) && Statuses.Contains(status))
            {
                query = query.Where(o => o.Status == status);
            }

            ViewData["Status"] = status;
            return View(await query.OrderByDescending(o => o.OrderDate).ToListAsync());
        }

        // POST: Orders/UpdateStatus (admin)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            if (!Statuses.Contains(status))
            {
                TempData["Error"] = "Invalid status.";
                return RedirectToAction(nameof(Manage));
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Order #{order.OrderID} is now {status}.";
            return RedirectToAction(nameof(Manage));
        }
    }
}

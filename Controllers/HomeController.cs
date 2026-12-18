using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MakeupStore.Models;

namespace MakeupStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly MakeupDbContext _context;

        public HomeController(MakeupDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var latest = await _context.Products
                .OrderByDescending(p => p.ProductID)
                .Take(8)
                .ToListAsync();
            return View(latest);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MakeupStore.Models;

namespace MakeupStore.Controllers
{
    public class ProductsController : Controller
    {
        private readonly MakeupDbContext _context;
        private readonly IWebHostEnvironment _env;

        public static readonly string[] Categories = { "Lips", "Eyes", "Face", "Nails", "Tools" };
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxImageSize = 2 * 1024 * 1024; // 2 MB

        public ProductsController(MakeupDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Products (everyone can view, with search and category filter)
        public async Task<IActionResult> Index(string? search, string? category)
        {
            var products = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                products = products.Where(p => p.Brand.Contains(search) || p.Name.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(category) && Categories.Contains(category))
            {
                products = products.Where(p => p.Category == category);
            }

            ViewData["Search"] = search;
            ViewData["Category"] = category;
            return View(await products.OrderBy(p => p.Brand).ThenBy(p => p.Name).ToListAsync());
        }

        // GET: Products/Details/5 (everyone can view)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(m => m.ProductID == id);
            if (product == null) return NotFound();

            return View(product);
        }

        // GET: Products/Create (admin only)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new Product());
        }

        // POST: Products/Create (admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Brand,Name,Category,Shade,Price,Description")] Product product, IFormFile? imageFile)
        {
            ValidateImage(imageFile);

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    product.ImagePath = await SaveImageAsync(imageFile);
                }

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: Products/Edit/5 (admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Products/Edit/5 (admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductID,Brand,Name,Category,Shade,Price,Description")] Product product, IFormFile? imageFile)
        {
            if (id != product.ProductID) return NotFound();

            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return NotFound();

            ValidateImage(imageFile);

            if (ModelState.IsValid)
            {
                existing.Brand = product.Brand;
                existing.Name = product.Name;
                existing.Category = product.Category;
                existing.Shade = product.Shade;
                existing.Price = product.Price;
                existing.Description = product.Description;

                if (imageFile != null && imageFile.Length > 0)
                {
                    DeleteImageFile(existing.ImagePath);
                    existing.ImagePath = await SaveImageAsync(imageFile);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            product.ImagePath = existing.ImagePath;
            return View(product);
        }

        // GET: Products/Delete/5 (admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(m => m.ProductID == id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Products/Delete (admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int ProductID)
        {
            var product = await _context.Products.FindAsync(ProductID);
            if (product != null)
            {
                DeleteImageFile(product.ImagePath);
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ---------- Image helpers ----------

        private void ValidateImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                ModelState.AddModelError("imageFile", "Only JPG, PNG or WEBP images are allowed.");
            }
            else if (file.Length > MaxImageSize)
            {
                ModelState.AddModelError("imageFile", "Image must be smaller than 2 MB.");
            }
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(folder);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = Guid.NewGuid().ToString("N") + ext;
            var fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/images/products/" + fileName;
        }

        private void DeleteImageFile(string? imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;

            var relative = imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.WebRootPath, relative);
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}

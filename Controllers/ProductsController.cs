using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceMVC.Data;
using EcommerceMVC.Models;
using Microsoft.AspNetCore.Http;

namespace EcommerceMVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ==========================
        // LIST
        // ==========================
        [AllowAnonymous]
        public async Task<IActionResult> Index(string q, int? categoryId, decimal? minPrice, decimal? maxPrice, string sort = "latest")
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            // Search by product name or description
            if (!string.IsNullOrWhiteSpace(q))
            {
                var trimmed = q.Trim().ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(trimmed) ||
                    (p.Description ?? "").ToLower().Contains(trimmed));
            }

            // Filter by category
            if (categoryId.HasValue && categoryId > 0)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            // Filter by price range
            if (minPrice.HasValue && minPrice >= 0)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue && maxPrice >= 0)
                query = query.Where(p => p.Price <= maxPrice.Value);

            // Apply sorting
            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name" => query.OrderBy(p => p.Name),
                _ => query.OrderByDescending(p => p.ProductId) // latest
            };

            var products = await query.ToListAsync();
            ViewBag.Categories = await _context.Categories.ToListAsync();

            return View(products);
        }

        // ==========================
        // DETAILS
        // ==========================
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // ==========================
        // CREATE - ADMIN ONLY
        // ==========================
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(new Product());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile image)
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();

            if (!ModelState.IsValid)
                return View(product);

            // Ensure a valid category is selected to avoid FK constraint violations.
            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == product.CategoryId);
            if (!categoryExists)
            {
                ModelState.AddModelError("CategoryId", "Please select a valid category.");
                return View(product);
            }

            if (image != null && image.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "images", "products");
                Directory.CreateDirectory(uploads);
                var ext = Path.GetExtension(image.FileName);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }
                product.ImageUrl = $"/images/products/{fileName}";
            }

            _context.Products.Add(product);
            try
            {
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                // Surface DB errors to the admin user and log minimal info
                ModelState.AddModelError(string.Empty, "Unable to save product. Please verify all fields and try again.");
                // In Development include exception message to help diagnose
                var env = HttpContext.RequestServices.GetService(typeof(IWebHostEnvironment)) as IWebHostEnvironment;
                if (env != null && env.IsDevelopment())
                {
                    ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                }
                return View(product);
            }
        }

        // ==========================
        // EDIT - ADMIN ONLY
        // ==========================
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile image)
        {
            if (id != product.ProductId)
                return NotFound();

            ViewBag.Categories = await _context.Categories.ToListAsync();

            var existing = await _context.Products.FindAsync(id);
            if (existing == null)
                return NotFound();

            // Only update fields that have been changed (non-empty/non-null values)
            if (!string.IsNullOrWhiteSpace(product.Name))
                existing.Name = product.Name;

            if (!string.IsNullOrWhiteSpace(product.Description))
                existing.Description = product.Description;

            if (product.Price > 0)
                existing.Price = product.Price;

            if (product.Quantity >= 0)
                existing.Quantity = product.Quantity;

            if (product.CategoryId > 0)
            {
                // Verify category exists before assigning to avoid FK constraint errors
                var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == product.CategoryId);
                if (!categoryExists)
                {
                    ModelState.AddModelError("CategoryId", "Please select a valid category.");
                    return View(product);
                }

                existing.CategoryId = product.CategoryId;
            }

            if (product.DiscountPercent.HasValue && product.DiscountPercent >= 0)
                existing.DiscountPercent = product.DiscountPercent;

            // Handle image upload if provided
            if (image != null && image.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "images", "products");
                Directory.CreateDirectory(uploads);
                var ext = Path.GetExtension(image.FileName);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }
                existing.ImageUrl = $"/images/products/{fileName}";
            }

            _context.Products.Update(existing);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Product updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ==========================
        // DELETE - ADMIN ONLY
        // ==========================
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

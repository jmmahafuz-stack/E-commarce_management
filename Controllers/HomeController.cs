using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using EcommerceMVC.Data;
using EcommerceMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string q, int? categoryId, int page = 1)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var trimmed = q.Trim();
                // search name, description, or category name
                query = query.Where(p =>
                    p.Name.Contains(trimmed) ||
                    (p.Description ?? "").Contains(trimmed) ||
                    (p.Category != null && p.Category.Name.Contains(trimmed)));
            }

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            // featured first (those with a discount), then newest
            query = query
                .OrderByDescending(p => p.DiscountPercent.HasValue ? 1 : 0)
                .ThenByDescending(p => p.ProductId);

            var total = query.Count();
            var totalPages = (int)Math.Ceiling(total / (double)PageSize);
            page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

            var products = query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            var vm = new ProductListViewModel
            {
                Products = products,
                Categories = _context.Categories.OrderBy(c => c.Name).ToList(),
                Query = q ?? string.Empty,
                SelectedCategoryId = categoryId,
                Page = page,
                TotalPages = totalPages
            };

            return View(vm);
        }
    }
}

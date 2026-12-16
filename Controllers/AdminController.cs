using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EcommerceMVC.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EcommerceMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Dashboard now provides counts + order status breakdown for chart
        public IActionResult Dashboard()
        {
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalProducts = _context.Products.Count();

            // Order status breakdown
            // Project only the Status column so EF generates a SQL query that doesn't select other
            // Order columns (e.g. ShippingAddress) which may not exist in the database.
            var statusCounts = _context.Orders
                .Select(o => o.Status)
                .AsEnumerable() // bring statuses to memory so null/empty checks are done in CLR
                .GroupBy(s => string.IsNullOrWhiteSpace(s) ? "Unknown" : s!)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            // JSON encode for the view (labels and values)
            ViewBag.OrderStatusLabels = JsonSerializer.Serialize(statusCounts.Select(s => s.Status));
            ViewBag.OrderStatusValues = JsonSerializer.Serialize(statusCounts.Select(s => s.Count));

            return View();
        }

        // Layout links use Admin/Index — redirect to Dashboard so the link works
        public IActionResult Index() => RedirectToAction(nameof(Dashboard));

        // ==========================
        // ORDER MANAGEMENT
        // ==========================
        public async Task<IActionResult> OrderManage()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            order.Status = "Approved";
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Order approved successfully!";
            return RedirectToAction(nameof(OrderManage));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            order.Status = "Rejected";
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Order rejected successfully!";
            return RedirectToAction(nameof(OrderManage));
        }
    }
}

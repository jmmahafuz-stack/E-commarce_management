using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using EcommerceMVC.Data;
using EcommerceMVC.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMVC.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Checkout - show cart summary and collect shipping + payment
        [HttpGet]
        public IActionResult Checkout()
        {
            // Admins shouldn't checkout — redirect to dashboard
            if (User.IsInRole("Admin"))
                return RedirectToAction("Dashboard", "Admin");

            var cart = GetCart();
            var vm = new CheckoutViewModel
            {
                CartItems = cart,
                TotalAmount = cart.Sum(i => i.Price * i.Qty),
                PaymentMethod = "Cash On Delivery"
            };

            return View(vm);
        }

        // POST: Checkout -> Place order + create payment record
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            // Admins shouldn't checkout — redirect to dashboard
            if (User.IsInRole("Admin"))
                return RedirectToAction("Dashboard", "Admin");

            if (!ModelState.IsValid)
            {
                // repopulate cart for redisplay
                model.CartItems = GetCart();
                model.TotalAmount = model.CartItems.Sum(i => i.Price * i.Qty);
                return View(model);
            }

            var cart = GetCart();
            if (!cart.Any())
            {
                ModelState.AddModelError(string.Empty, "Your cart is empty.");
                model.CartItems = cart;
                model.TotalAmount = 0;
                return View(model);
            }

            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var userId))
                return RedirectToAction("Login", "Account");

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                TotalAmount = cart.Sum(i => i.Price * i.Qty),
                ShippingAddress = model.ShippingAddress
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            foreach (var item in cart)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Qty,
                    Price = item.Price
                };
                await _context.OrderItems.AddAsync(orderItem);
            }

            var payment = new Payment
            {
                OrderId = order.OrderId,
                PaymentMethod = model.PaymentMethod,
                PaymentStatus = model.PaymentMethod == "Online" ? "Pending" : "Pending",
                PaymentDate = DateTime.UtcNow
            };

            await _context.Payments.AddAsync(payment);

            await _context.SaveChangesAsync();

            // Clear cart
            HttpContext.Session.Remove("cart");

            return RedirectToAction("OrderDetails", new { id = order.OrderId });
        }

        public IActionResult MyOrders()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var userId))
                return RedirectToAction("Login", "Account");

            IQueryable<Order> query = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product);

            if (!User.IsInRole("Admin"))
                query = query.Where(o => o.UserId == userId);

            var orders = query.OrderByDescending(o => o.OrderDate).ToList();
            return View(orders);
        }

        public IActionResult OrderDetails(int id)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var userId))
                return RedirectToAction("Login", "Account");

            var order = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null) return NotFound();

            if (!User.IsInRole("Admin") && order.UserId != userId)
                return Forbid();

            return View(order);
        }

        // POST: Cancel an order
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var userId))
                return RedirectToAction("Login", "Account");

            // Only admin or owner can cancel
            if (!User.IsInRole("Admin") && order.UserId != userId)
                return Forbid();

            // Only allow cancel when pending (you can change rules here)
            var status = (order.Status ?? "").ToLowerInvariant();
            if (status != "pending" && status != "")
            {
                // cannot cancel non-pending orders
                TempData["OrderMessage"] = "Only pending orders can be cancelled.";
                return RedirectToAction("MyOrders");
            }

            order.Status = "Cancelled";
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            TempData["OrderMessage"] = "Order cancelled.";
            return RedirectToAction("MyOrders");
        }

        // helper: read cart from session
        private List<CartItem> GetCart()
        {
            var cartData = HttpContext.Session.GetString("cart");
            return cartData == null
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(cartData) ?? new List<CartItem>();
        }
    }
}

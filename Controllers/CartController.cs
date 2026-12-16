using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using EcommerceMVC.Data;
using EcommerceMVC.Models;

namespace EcommerceMVC.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================
        // VIEW CART
        // ==========================
        [HttpGet]
        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        // ==========================
        // ADD ITEM TO CART
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int id, string returnUrl = null)
        {
            var cart = GetCart();
            var product = _context.Products.Find(id);

            if (product == null)
                return RedirectToAction("Index", "Products");

            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = id,
                    Name = product.Name,
                    Price = product.DisplayPrice,
                    Qty = 1
                });
            }
            else
            {
                item.Qty++;
            }

            SaveCart(cart);

            TempData["CartSuccess"] = $"{product.Name} successfully added to cart.";

            // Redirect back to current page if returnUrl exists
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Products");
        }

        // ==========================
        // UPDATE ITEM QUANTITY
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int id, int qty, string returnUrl = null)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                if (qty <= 0)
                    cart.RemoveAll(x => x.ProductId == id);
                else
                    item.Qty = qty;

                SaveCart(cart);
                TempData["CartSuccess"] = "Cart updated successfully.";
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }

        // ==========================
        // REMOVE ITEM FROM CART
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id, string returnUrl = null)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.ProductId == id);
            SaveCart(cart);

            TempData["CartSuccess"] = "Item removed from cart.";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }

        // ==========================
        // HELPER: GET CART FROM SESSION
        // ==========================
        private List<CartItem> GetCart()
        {
            var data = HttpContext.Session.GetString("cart");
            return string.IsNullOrEmpty(data)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(data) ?? new List<CartItem>();
        }

        // ==========================
        // HELPER: SAVE CART TO SESSION
        // ==========================
        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("cart", JsonConvert.SerializeObject(cart));
        }
    }
}

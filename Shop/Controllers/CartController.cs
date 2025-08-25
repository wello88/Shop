using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Shop.Data;
using Shop.Models;
using Shop.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace Shop.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show Cart
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Fetch product details for display
            var cartDetails = cart.Select(c => new
            {
                Product = _context.Products.FirstOrDefault(p => p.Id == c.ProductId),
                Quantity = c.Quantity
            }).ToList();

            return View(cartDetails);
        }

        // Add Item
        public IActionResult AddToCart(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            var cartItem = cart.FirstOrDefault(c => c.ProductId == id);

            if (cartItem == null)
            {
                cart.Add(new CartItem { ProductId = id, Quantity = 1 });
            }
            else
            {
                cartItem.Quantity++;
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);

            return RedirectToAction("Index", "Products"); // redirect back to products
        }

        // Remove Item
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            var cartItem = cart.FirstOrDefault(c => c.ProductId == id);

            if (cartItem != null)
            {
                cart.Remove(cartItem);
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return RedirectToAction("Index");
        }
    }
}

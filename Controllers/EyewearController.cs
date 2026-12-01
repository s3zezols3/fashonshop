using System.Text.Json;
using FashionEyewearStore.Data;
using FashionEyewearStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FashionEyewearStore.Controllers
{
    public class EyewearController : Controller
    {
        private const string CartSessionKey = "EyewearCart";
        private readonly AppDbContext _context;

        public EyewearController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? category, string? search)
        {
            var query = _context.EyewearProducts.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(category) && category != "Tất cả")
            {
                query = query.Where(p => p.Category == category);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search) ||
                    p.FrameShape.Contains(search));
            }

            ViewBag.Categories = new[] { "Tất cả", "Kính râm", "Gọng cận", "Kính chống ánh sáng xanh" };
            ViewBag.SelectedCategory = category ?? "Tất cả";
            ViewBag.Search = search ?? string.Empty;
            ViewBag.CartCount = GetCart().Sum(c => c.Quantity);

            return View(await query.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int id)
        {
            var product = await _context.EyewearProducts.FindAsync(id);
            if (product == null) return NotFound();

            var cart = GetCart();
            var existing = cart.FirstOrDefault(c => c.Product.Id == id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Product = new EyewearProduct
                    {
                        Id = product.Id,
                        Name = product.Name,
                        Category = product.Category,
                        FrameShape = product.FrameShape,
                        Price = product.Price,
                        ImageUrl = product.ImageUrl
                    },
                    Quantity = 1
                });
            }

            SaveCart(cart);
            TempData["Message"] = $"Đã thêm \"{product.Name}\" vào giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Cart()
        {
            var cart = GetCart();
            ViewBag.Total = cart.Sum(c => c.Subtotal);
            return View(cart);
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.Product.Id == id);
            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(string customerName, string phone, string address)
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction(nameof(Cart));

            var order = new Order
            {
                CustomerName = customerName,
                Phone = phone,
                Address = address,
                TotalAmount = cart.Sum(c => c.Subtotal),
                Items = cart.Select(c => new OrderItem
                {
                    EyewearProductId = c.Product.Id,
                    ProductName = c.Product.Name,
                    UnitPrice = c.Product.Price,
                    Quantity = c.Quantity
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove(CartSessionKey);
            TempData["OrderSuccess"] = $"Cảm ơn {customerName}! Đơn hàng #{order.Id} đã lưu vào hệ thống.";
            return RedirectToAction(nameof(Index));
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CartSessionKey);
            return string.IsNullOrEmpty(json)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
        }
    }
}

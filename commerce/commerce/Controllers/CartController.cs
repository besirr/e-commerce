using commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace commerce.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return RedirectToAction("LoginPage", "LoginScreen");

            var cartItems = _context.CartItem
                .Where(c => c.UserId == user.UserId)
                .OrderByDescending(c => c.AddedAt)
                .ToList();

            var productIds = cartItems.Select(c => c.ProductId).ToList();
            var products = _context.Product
                .Where(p => productIds.Contains(p.Id))
                .ToDictionary(p => p.Id);

            var categoryIds = products.Values.Select(p => p.CategoryId).Distinct().ToList();
            var categories = _context.Category
                .Where(c => categoryIds.Contains(c.Id))
                .ToDictionary(c => c.Id, c => c.CategoryName);

            ViewBag.Products = products;
            ViewBag.Categories = categories;

            return View(cartItems);
        }

        [HttpGet]
        public IActionResult Count()
        {
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return Json(new { count = 0 });
            var count = _context.CartItem
                .Where(c => c.UserId == user.UserId)
                .Sum(c => (int?)c.Quantity) ?? 0;
            return Json(new { count });
        }

        [HttpPost]
        public IActionResult Add(int productId, int quantity = 1)
        {
            var isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                if (isAjax) return Json(new { success = false, redirect = "/LoginScreen/LoginPage" });
                return RedirectToAction("LoginPage", "LoginScreen");
            }

            var product = _context.Product.FirstOrDefault(p => p.Id == productId && p.IsActive);
            if (product == null)
            {
                if (isAjax) return Json(new { success = false, message = "Ürün bulunamadı." });
                return RedirectToAction("Catalog", "Product");
            }

            var existing = _context.CartItem.FirstOrDefault(c => c.UserId == user.UserId && c.ProductId == productId);
            int currentQty = existing?.Quantity ?? 0;

            if (product.MaxPurchaseLimit.HasValue)
            {
                int limit = product.MaxPurchaseLimit.Value;
                if (currentQty + quantity > limit)
                {
                    var remaining = limit - currentQty;
                    if (isAjax)
                        return Json(new { success = false, message = remaining <= 0
                            ? $"Bu üründen en fazla {limit} adet alabilirsiniz."
                            : $"En fazla {remaining} adet daha alabilirsiniz. (Limit: {limit})" });
                    return RedirectToAction("Catalog", "Product");
                }
            }

            if (currentQty + quantity > product.Stock)
            {
                var remaining = product.Stock - currentQty;
                if (isAjax)
                    return Json(new { success = false, message = remaining <= 0
                        ? "Bu ürün sepetinizde zaten maksimum stok adedinde."
                        : $"En fazla {remaining} adet daha ekleyebilirsiniz. (Stok: {product.Stock})" });
                return RedirectToAction("Catalog", "Product");
            }

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _context.CartItem.Add(new CartItem
                {
                    UserId = user.UserId,
                    ProductId = productId,
                    Quantity = quantity,
                    AddedAt = DateTime.Now
                });
            }
            _context.SaveChanges();

            if (isAjax)
            {
                var count = _context.CartItem.Where(c => c.UserId == user.UserId).Sum(c => c.Quantity);
                return Json(new { success = true, cartCount = count, productName = product.ProductName });
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return RedirectToAction("LoginPage", "LoginScreen");

            var item = _context.CartItem.FirstOrDefault(c => c.Id == id && c.UserId == user.UserId);
            if (item != null)
            {
                _context.CartItem.Remove(item);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                if (isAjax) return Json(new { success = false, redirect = "/LoginScreen/LoginPage" });
                return RedirectToAction("LoginPage", "LoginScreen");
            }

            var item = _context.CartItem.FirstOrDefault(c => c.Id == id && c.UserId == user.UserId);
            if (item == null)
            {
                if (isAjax) return Json(new { success = false });
                return RedirectToAction("Index");
            }

            bool removed = false;
            int newQuantity = quantity;
            string productName = "";

            if (quantity <= 0)
            {
                _context.CartItem.Remove(item);
                removed = true;
            }
            else
            {
                var product = _context.Product.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    productName = product.ProductName;
                    if (product.MaxPurchaseLimit.HasValue && quantity > product.MaxPurchaseLimit.Value)
                    {
                        if (isAjax)
                            return Json(new { success = false, message = $"Bu üründen en fazla {product.MaxPurchaseLimit.Value} adet alabilirsiniz." });
                        quantity = product.MaxPurchaseLimit.Value;
                    }
                    else if (quantity > product.Stock)
                    {
                        if (isAjax)
                            return Json(new { success = false, message = $"En fazla {product.Stock} adet ekleyebilirsiniz. (Stok: {product.Stock})" });
                        quantity = product.Stock;
                    }
                }
                item.Quantity = quantity;
                newQuantity = quantity;
            }
            _context.SaveChanges();

            if (isAjax)
            {
                var allItems = _context.CartItem.Where(c => c.UserId == user.UserId).ToList();
                var productIds = allItems.Select(c => c.ProductId).ToList();
                var allProds = _context.Product.Where(p => productIds.Contains(p.Id)).ToDictionary(p => p.Id);
                decimal cartTotal = allItems.Sum(i => allProds.ContainsKey(i.ProductId) ? allProds[i.ProductId].Price * i.Quantity : 0);
                int cartCount = allItems.Sum(i => i.Quantity);
                decimal lineTotal = 0;
                if (!removed && allProds.ContainsKey(item.ProductId))
                    lineTotal = allProds[item.ProductId].Price * newQuantity;

                return Json(new
                {
                    success = true,
                    removed,
                    newQuantity,
                    cartCount,
                    productName,
                    lineTotal = lineTotal.ToString("N2"),
                    cartTotal = cartTotal.ToString("N2"),
                    totalQty = cartCount
                });
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Clear()
        {
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return RedirectToAction("LoginPage", "LoginScreen");

            var items = _context.CartItem.Where(c => c.UserId == user.UserId).ToList();
            _context.CartItem.RemoveRange(items);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

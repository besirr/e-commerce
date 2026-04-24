using commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace commerce.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Catalog(int? categoryId, string? search)
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");

            var query = _context.Product.Where(p => p.IsActive).AsQueryable();

            if (categoryId.HasValue)
            {
                var childIds = _context.Category
                    .Where(c => c.ParentCategoryId == categoryId.Value)
                    .Select(c => c.Id)
                    .ToList();
                childIds.Add(categoryId.Value);
                query = query.Where(p => childIds.Contains(p.CategoryId));
            }

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.ProductName.Contains(search));

            var products = query.OrderByDescending(p => p.CreatedAt).ToList();

            var categoryIds = products.Select(p => p.CategoryId).Distinct().ToList();
            var categories = _context.Category
                .Where(c => categoryIds.Contains(c.Id))
                .ToDictionary(c => c.Id, c => c.CategoryName);

            Models.Category? selectedCategory = null;
            if (categoryId.HasValue)
                selectedCategory = _context.Category.FirstOrDefault(c => c.Id == categoryId.Value);

            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = selectedCategory;
            ViewBag.CategoryId = categoryId;
            ViewBag.Search = search ?? "";

            return View(products);
        }

        public IActionResult MyProducts()
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return RedirectToAction("LoginPage", "LoginScreen");

            var products = _context.Product
                .Where(p => p.SellerId == user.UserId)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            var categoryIds = products.Select(p => p.CategoryId).Distinct().ToList();
            var categories = _context.Category
                .Where(c => categoryIds.Contains(c.Id))
                .ToDictionary(c => c.Id, c => c.CategoryName);

            ViewBag.Categories = categories;
            return View(products);
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            var parentCategories = _context.Category
                .Where(c => c.ParentCategoryId == null)
                .ToList();
            ViewBag.ParentCategories = parentCategories;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product, IFormFile? photo)
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return RedirectToAction("LoginPage", "LoginScreen");

            product.SellerId = user.UserId;
            product.CreatedAt = DateTime.Now;

            if (photo != null && photo.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(photo.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }
                product.ImagePath = "/uploads/" + fileName;
            }

            _context.Product.Add(product);
            _context.SaveChanges();
            return RedirectToAction("MyProducts");
        }

        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return RedirectToAction("LoginPage", "LoginScreen");

            var product = _context.Product.FirstOrDefault(p => p.Id == id && p.SellerId == user.UserId);
            if (product != null)
            {
                _context.Product.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("MyProducts");
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return RedirectToAction("LoginPage", "LoginScreen");

            var product = _context.Product.FirstOrDefault(p => p.Id == id && p.SellerId == user.UserId);
            if (product == null) return RedirectToAction("MyProducts");

            var parentCategories = _context.Category.Where(c => c.ParentCategoryId == null).ToList();
            ViewBag.ParentCategories = parentCategories;

            var selectedCategory = _context.Category.FirstOrDefault(c => c.Id == product.CategoryId);
            ViewBag.SelectedParentId = selectedCategory?.ParentCategoryId;

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(Product product, IFormFile? photo)
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return RedirectToAction("LoginPage", "LoginScreen");

            var existing = _context.Product.FirstOrDefault(p => p.Id == product.Id && p.SellerId == user.UserId);
            if (existing == null) return RedirectToAction("MyProducts");

            existing.ProductName = product.ProductName;
            existing.CategoryId = product.CategoryId;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.Description = product.Description;
            existing.IsActive = product.IsActive;
            existing.MaxPurchaseLimit = product.MaxPurchaseLimit;

            if (photo != null && photo.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(photo.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }
                existing.ImagePath = "/uploads/" + fileName;
            }

            _context.SaveChanges();
            return RedirectToAction("MyProducts");
        }

        [HttpGet]
        public IActionResult GetSubcategories(int parentId)
        {
            var subcategories = _context.Category
                .Where(c => c.ParentCategoryId == parentId)
                .Select(c => new { c.Id, c.CategoryName })
                .ToList();
            return Json(subcategories);
        }
    }
}

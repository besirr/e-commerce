using commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace commerce.Controllers
{
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");

            var allCategories = _context.Category.ToList();
            var parentCategories = allCategories.Where(c => c.ParentCategoryId == null).ToList();
            var productCounts = _context.Product
                .GroupBy(p => p.CategoryId)
                .ToDictionary(g => g.Key, g => g.Count());

            ViewBag.AllCategories = allCategories;
            ViewBag.ProductCounts = productCounts;

            return View(allCategories);
        }

        public IActionResult Manage()
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            var authority = HttpContext.Session.GetString("Authority");
            if (authority != "1") return RedirectToAction("LoginPage", "LoginScreen");

            var allCategories = _context.Category.ToList();
            var parentNames = allCategories
                .Where(c => c.ParentCategoryId == null)
                .ToDictionary(c => c.Id, c => c.CategoryName);

            ViewBag.ParentCategories = allCategories.Where(c => c.ParentCategoryId == null).ToList();
            ViewBag.ParentNames = parentNames;

            return View(allCategories);
        }

        [HttpPost]
        public IActionResult Add(string categoryName, int? parentCategoryId)
        {
            var authority = HttpContext.Session.GetString("Authority");
            if (authority != "1") return RedirectToAction("LoginPage", "LoginScreen");

            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                var category = new Category
                {
                    CategoryName = categoryName.Trim(),
                    ParentCategoryId = parentCategoryId == 0 ? null : parentCategoryId
                };
                _context.Category.Add(category);
                _context.SaveChanges();
            }
            return RedirectToAction("Manage");
        }

        [HttpPost]
        public IActionResult Edit(int id, string categoryName, int? parentCategoryId)
        {
            var authority = HttpContext.Session.GetString("Authority");
            if (authority != "1") return RedirectToAction("LoginPage", "LoginScreen");

            var category = _context.Category.FirstOrDefault(c => c.Id == id);
            if (category != null)
            {
                category.CategoryName = categoryName.Trim();
                category.ParentCategoryId = parentCategoryId == 0 ? null : parentCategoryId;
                _context.SaveChanges();
            }
            return RedirectToAction("Manage");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var authority = HttpContext.Session.GetString("Authority");
            if (authority != "1") return RedirectToAction("LoginPage", "LoginScreen");

            var category = _context.Category.FirstOrDefault(c => c.Id == id);
            if (category != null)
            {
                var subcategories = _context.Category.Where(c => c.ParentCategoryId == id).ToList();
                _context.Category.RemoveRange(subcategories);
                _context.Category.Remove(category);
                _context.SaveChanges();
            }
            return RedirectToAction("Manage");
        }
    }
}

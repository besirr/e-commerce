using Microsoft.AspNetCore.Mvc;

namespace commerce.ViewComponents
{
    public class CategorySidebarViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public CategorySidebarViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var categories = _context.Category
                .Where(c => c.ParentCategoryId == null)
                .OrderBy(c => c.CategoryName)
                .ToList();
            return View(categories);
        }
    }
}

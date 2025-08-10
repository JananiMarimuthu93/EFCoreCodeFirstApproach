using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class CategoryController : Controller
    {
        private readonly CourseContext _context;

        public CategoryController(CourseContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var CategoriesWithCourses = _context.Categories.Include(c => c.Courses);
            return View(await CategoriesWithCourses.ToListAsync());
        }

        public IActionResult Details(int? id)
        {
            Category category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            return View(category);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
            _context.Add(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int? id)
        {
            Category category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            return View(category);
        }

        [HttpPost]
        public IActionResult Edit(int id,Category new_category)
        {
            Category exist_category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            exist_category.CategoryName=new_category.CategoryName;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int? id)
        {
            Category category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            Category deleting_category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            _context.Categories.Remove(deleting_category);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}

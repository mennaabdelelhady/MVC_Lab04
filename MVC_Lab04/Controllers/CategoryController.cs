using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Lab04.Data;
using MVC_Lab04.Models;

namespace MVC_Lab04.Controllers
{
    public class CategoryController : Controller
    {
        AppDbContext context;

        public CategoryController(AppDbContext _context)
        {
            context = _context;
        }

        public IActionResult Index()
        {
            var categories = context.Categories.ToList();

            return View(categories);
        }

        public IActionResult Details(int id)
        {
            var category = context.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Id == id);

            return View(category);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                context.Categories.Add(category);

                context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(category);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = context.Categories.Find(id);

            return View(category);
        }

        [HttpPost]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                context.Categories.Update(category);

                context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(category);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = context.Categories.Find(id);

            return View(category);
        }

        [HttpPost]
        public IActionResult Delete(Category category)
        {
            var oldCategory = context.Categories.Find(category.Id);

            context.Categories.Remove(oldCategory);

            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
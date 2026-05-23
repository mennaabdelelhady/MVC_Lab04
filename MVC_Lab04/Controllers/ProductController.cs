using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVC_Lab04.Data;
using MVC_Lab04.Models;
using MVC_Lab04.ViewModels;

namespace MVC_Lab04.Controllers
{
    public class ProductController : Controller
    {
        AppDbContext context;

        public ProductController(AppDbContext _context)
        {
            context = _context;
        }

        public IActionResult Index()
        {
            var products = context.Products
                .Include(p => p.Category)
                .ToList();

            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);

            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ProductVM vm = new ProductVM();

            vm.Product = new Product();

            vm.Categories = context.Categories
                .Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToList();

            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(ProductVM vm)
        {
            if (vm.Product == null)
            {
                return Content("Product is NULL");
            }

            bool exists = context.Products
                .Any(p => p.Title == vm.Product.Title);

            if (exists)
            {
                ModelState.AddModelError(
                    "Product.Title",
                    "Title already exists");
            }

            if (ModelState.IsValid)
            {
                context.Products.Add(vm.Product);

                context.SaveChanges();

                return RedirectToAction("Index");
            }

            vm.Categories = context.Categories
                .Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToList();

            return View(vm);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = context.Products.Find(id);

            ProductVM vm = new ProductVM();

            vm.Product = product;

            vm.Categories = context.Categories
                .Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToList();

            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(int id, ProductVM vm)
        {
            if (ModelState.IsValid)
            {
                context.Products.Update(vm.Product);

                context.SaveChanges();

                return RedirectToAction("Index");
            }

            vm.Categories = context.Categories
                .Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToList();

            return View(vm);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);

            return View(product);
        }

        [HttpPost]
        public IActionResult Delete(Product product)
        {
            var oldProduct = context.Products.Find(product.Id);

            context.Products.Remove(oldProduct);

            context.SaveChanges();

            return RedirectToAction("Index");
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult CheckTitle(string title)
        {
            var product = context.Products
                .FirstOrDefault(p => p.Title == title);

            if (product == null)
            {
                return Json(true);
            }

            return Json("Title already exists");
        }
    }
}
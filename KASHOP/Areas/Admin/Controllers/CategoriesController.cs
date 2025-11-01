using KASHOP.Data;
using KASHOP.Models;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var a = context.Categories.ToList();
            return View(a);
        }
        public IActionResult Create()
        {
            return View("Create", new Category());
        }
        public IActionResult Store(Category request)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", request);
            }
            context.Categories.Add(request);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var a = context.Categories.Find(id);
            return View(a);
        }

        public IActionResult Update(Category request)
        {
            if (ModelState.IsValid)
            {
                context.Categories.Update(request);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));

            }
            return View("Edit", request);
        }

        public IActionResult Remove(int id)
        {
            var a = context.Categories.Find(id);
            context.Categories.Remove(a);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}

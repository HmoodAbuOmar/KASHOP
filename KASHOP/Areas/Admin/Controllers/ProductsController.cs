using KASHOP.Data;
using KASHOP.Models;
using KASHOP.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KASHOP.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class ProductsController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            //var products = context.Products.Join(context.Categories, p => p.CategoryId, c => c.Id,
            //(p, c) => new
            //{
            //    p.Id,
            //    p.Name,
            //    p.Price,
            //    p.Description,
            //    p.Image,
            //    CategoryName = c.Name
            //});
            var products = context.Products.Include(p => p.Category).ToList();
            var productsVm = new List<ProductsViewModel>();

            foreach (var item in products)
            {
                {
                    var vm = new ProductsViewModel
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Description = item.Description,
                        Price = item.Price,
                        ImageUrl = $"{Request.Scheme}://{Request.Host}/images/{item.Image}",
                        CategoryName = item.Category.Name
                    };
                    productsVm.Add(vm);
                }
            }
            return View(productsVm);

        }
        public IActionResult Create()
        {
            ViewBag.Categories = context.Categories.ToList();

            return View(new Product());
        }
        public IActionResult Edit(int id)
        {
            var product = context.Products.Find(id);
            ViewBag.Categories = context.Categories.ToList();

            return View(product);
        }
        [ValidateAntiForgeryToken]
        public IActionResult Store(Product request, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString();
                fileName += Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", fileName);

                using (var aa = System.IO.File.Create(filePath))
                {
                    file.CopyTo(aa);
                }
                request.Image = fileName;
                context.Products.Add(request);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = context.Categories.ToList();
            return View("Create", request);
        }
        public IActionResult Update(Product request, IFormFile? File)
        {
            context.Products.Update(request);
            return View();
        }
        public IActionResult Remove(int id)
        {
            var product = context.Products.Find(id);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", product.Image);
            System.IO.File.Delete(filePath);
            context.Products.Remove(product);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}

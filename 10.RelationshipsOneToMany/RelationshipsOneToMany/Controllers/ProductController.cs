using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RelationshipsOneToMany.Data;
using RelationshipsOneToMany.Models;
using RelationshipsOneToMany.ViewModels;

namespace RelationshipsOneToMany.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext context;

        public ProductController(ApplicationDbContext context)
        {
            this.context = context;
        }
        public IActionResult Index()
        {
            var products = context.Products.Include(p => p.Category).ToList();
            return View(products);
        }

        public IActionResult Add()
        {
            var viewModel = new AddProductViewModel
            {
                Categories = context.Categories.ToList()
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddProductViewModel model)
        {
            if (ModelState.IsValid) {
                var product = new Product
                {
                    ProductName = model.ProductName,
                    Price = model.Price,
                    CategoryId = model.CategoryId
                };

                await context.Products.AddAsync(product);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }
    }
}

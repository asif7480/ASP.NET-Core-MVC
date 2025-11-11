using _06.CRUD.Data;
using _06.CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _06.CRUD.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext context;
        public ProductController(ApplicationDbContext context)
        {
            this.context = context;
        }
        public async Task<IActionResult>  Index()
        {
            var products = await context.Products.ToListAsync();
            return View(products);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(Product product)
        {
            if (ModelState.IsValid)
            {
                await context.Products.AddAsync(product);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        public IActionResult Edit(int id)
        {
            var product = context.Products.Find(id);
            if (product == null) 
            {
                return NotFound();   
            }
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            var productExists = await context.Products.FindAsync(id);
            if (productExists == null)
            {
                return NotFound();
            }
            if (ModelState.IsValid) 
            {
                //context.Products.Update(product);
                productExists.ProductName = product.ProductName;
                productExists.ProductDescription = product.ProductDescription;
                productExists.Price = product.Price;

                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View();
        }

        public async Task<IActionResult> Delete(int id) 
        {
            var productExists = await context.Products.FindAsync(id);
            if (productExists == null)
            {
                return NotFound();
            }

            context.Products.Remove(productExists);
            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}

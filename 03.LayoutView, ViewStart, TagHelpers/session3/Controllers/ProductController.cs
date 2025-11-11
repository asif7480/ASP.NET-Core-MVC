using Microsoft.AspNetCore.Mvc;
using session3.Models;

namespace session3.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            return Content("Form has been submitted.");
        }

    }
}

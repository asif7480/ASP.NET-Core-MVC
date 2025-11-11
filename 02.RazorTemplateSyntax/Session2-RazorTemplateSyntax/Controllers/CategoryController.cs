using Microsoft.AspNetCore.Mvc;

namespace Session2_RazorTemplateSyntax.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AddCategory()
        {
            return View();
        }

    }
}

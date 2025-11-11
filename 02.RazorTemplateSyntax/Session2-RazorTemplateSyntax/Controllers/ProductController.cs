using Microsoft.AspNetCore.Mvc;

namespace Session2_RazorTemplateSyntax.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}

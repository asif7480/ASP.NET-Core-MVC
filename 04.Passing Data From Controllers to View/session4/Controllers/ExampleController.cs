using Microsoft.AspNetCore.Mvc;

namespace session4.Controllers
{
    public class ExampleController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Username = "Asif Ahmed Khan";
            ViewBag.Email = "asif@gmail.com";

            ViewData["Username"] = "Asif";
            TempData["tempData"] = "some temp data";
            return View();
            //return RedirectToAction("AnotherView");
        }

        public IActionResult AnotherView() 
        {

            return View();
        }
    }
}

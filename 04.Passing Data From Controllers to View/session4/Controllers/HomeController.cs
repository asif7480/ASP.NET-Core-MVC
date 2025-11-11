using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using session4.Models;

namespace session4.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            //var employee = new Employee
            //{
            //    Id = 101,
            //    EmployeeName = "Aslam",
            //    Department = "QA",
            //    Salary = 65000
            //};

            //return View(employee);

            var employees = new List<Employee>
            {
                new Employee { Id=1001, EmployeeName="Hanzla", Department="Networks", Salary= 55000 },
                new Employee { Id=1002, EmployeeName="Owais", Department="Finance", Salary= 55000 }
            }; 
            return View(employees);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

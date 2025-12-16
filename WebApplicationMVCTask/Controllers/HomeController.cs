using Microsoft.AspNetCore.Mvc;

namespace WebApplicationMVCTask.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            try
            {
                List<string> cars = new List<string>
                {
                "Toyota",
                "Honda",
                "Ford",
                "Mercedes",
                "BMW"
            };
                ViewData["Cars"] = cars;
                ViewBag.isSuccess = true;
                if (cars.Count == 0)
                    ViewBag.isSuccess = false;
                return View();

            }

            catch
            {
                ViewBag.isSuccess = false;
                return View("Error");
            }
        }
        
        public IActionResult Message()
        {
            bool isSuccess = true;
            ViewBag.IsSuccess = isSuccess;
            return View();
        }
    }
}

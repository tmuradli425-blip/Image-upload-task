using Microsoft.AspNetCore.Mvc;

namespace Image_Upload_and_Slider_CRUD.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

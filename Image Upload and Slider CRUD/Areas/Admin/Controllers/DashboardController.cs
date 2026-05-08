using Microsoft.AspNetCore.Mvc;

namespace Image_Upload_and_Slider_CRUD.Areas.Admin.Contrellers
{
    public class DashboardController : Controller
    {
        [Area("Admin")]
        public IActionResult Index()
        {
            return View();
        }
    }
}

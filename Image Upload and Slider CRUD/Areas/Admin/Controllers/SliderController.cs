
using Image_Upload_and_Slider_CRUD.DAL;
using Image_Upload_and_Slider_CRUD.Models;
using Image_Upload_and_Slider_CRUD.Utilities.Image;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Threading.Tasks;

namespace Image_Upload_and_Slider_CRUD.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _context;
        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            List<Slider> sliders = _context.Sliders.ToList();
            return View(sliders);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult Create(Slider slider)
        {
            if (!slider.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View(slider);
            }

            if (slider.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Image file must be maximum 2MB");
                return View(slider);
            }

            slider.ImageUrl = slider.ImageFile.SaveImage("uploads/sliders", _env);

            if (!ModelState.IsValid)
            {
                return View(slider);
            }

            _context.Sliders.Add(slider);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult SoftDelete(int id)
        {
            var slider = _context.Sliders.Find(id);
            if (slider == null) return NotFound();
            slider.IsDeleted = true;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult HardDelete(int id)
        {
            var slider = _context.Sliders.Find(id);
            if (slider == null) return NotFound();
            _context.Sliders.Remove(slider);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var slider = _context.Sliders.Find(id);

            if (slider == null)
                return NotFound();

            return View(slider);
        }
        [HttpPost]
        public IActionResult Restore(int id)
        {
            var slider = _context.Sliders.Find(id);

            if (slider == null)
                return NotFound();

            slider.IsDeleted = false;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
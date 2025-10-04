using Fiorella_BackEnd_MVC.Data;
using Fiorella_BackEnd_MVC.ViewModels.Slider;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fiorella_BackEnd_MVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        public SliderController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<SliderVM> sliders = await _context.Sliders.Select(s=> new SliderVM
            {
                Id = s.Id,
                Image = s.Image
            }).ToListAsync();
            return View(sliders);
        }
    }
}

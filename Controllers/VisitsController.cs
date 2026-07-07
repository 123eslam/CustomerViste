using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisitApp.Data;
using VisitApp.Models;

namespace VisitApp.Controllers
{
    public class VisitsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public VisitsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var visits = await _context.Visits
                .Include(v => v.Customer)
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync();

            return View(visits);
        }

        public async Task<IActionResult> Details(int id)
        {
            var visit = await _context.Visits
                .Include(v => v.Customer)
                .Include(v => v.Images)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (visit == null)
                return NotFound();

            return View(visit);
        }

        public async Task<IActionResult> Create()
        {
            await LoadCustomersDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Visit visit, List<IFormFile> images)
        {
            if (!ModelState.IsValid)
            {
                await LoadCustomersDropdown();
                return View(visit);
            }

            _context.Visits.Add(visit);
            await _context.SaveChangesAsync(); 

            if (images != null && images.Count > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsFolder);

                foreach (var image in images)
                {
                    if (image.Length == 0) continue;

                    var fileName = $"{Guid.NewGuid()}_{image.FileName}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    _context.VisitImages.Add(new VisitImage
                    {
                        VisitId = visit.Id,
                        ImagePath = "/uploads/" + fileName
                    });
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCustomersDropdown()
        {
            ViewBag.Customers = await _context.Customers.ToListAsync();
        }
    }
}

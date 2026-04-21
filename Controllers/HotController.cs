using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyTourSite.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MyTourSite.Controllers
{
    public class HotController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HotController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string search, string sortBy = "discount")
        {
            var query = _context.HotTours.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(h => h.Title.Contains(search));
            query = sortBy switch
            {
                "price" => query.OrderBy(h => h.Price),
                "date" => query.OrderBy(h => h.DepartureDate),
                _ => query.OrderByDescending(h => h.DiscountPercent)
            };
            var tours = await query.ToListAsync();
            ViewBag.Search = search;
            ViewBag.SortBy = sortBy;
            return View(tours);
        }

        public async Task<IActionResult> Details(int id)
        {
            var tour = await _context.HotTours.FindAsync(id);
            if (tour == null) return NotFound();
            return View(tour);
        }
    }
}
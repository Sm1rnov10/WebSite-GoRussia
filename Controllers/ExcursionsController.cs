using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyTourSite.Data;
using MyTourSite.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MyTourSite.Controllers
{
    public class ExcursionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ExcursionsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string search, string sortBy = "popularity")
        {
            var query = _context.Excursions.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(e => e.Title.Contains(search) || e.Description.Contains(search));
            query = sortBy switch
            {
                "price_asc" => query.OrderBy(e => e.Price),
                "price_desc" => query.OrderByDescending(e => e.Price),
                "duration" => query.OrderBy(e => e.DurationHours),
                _ => query.OrderBy(e => e.Rating)
            };
            var excursions = await query.ToListAsync();
            ViewBag.Search = search;
            ViewBag.SortBy = sortBy;
            return View(excursions);
        }

        public async Task<IActionResult> Details(int id)
        {
            var excursion = await _context.Excursions.FindAsync(id);
            if (excursion == null) return NotFound();
            return View(excursion);
        }
    }
}
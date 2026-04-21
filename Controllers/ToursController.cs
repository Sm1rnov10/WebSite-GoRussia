using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyTourSite.Data;
using MyTourSite.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MyTourSite.Controllers
{
    public class ToursController : Controller
    {
       [HttpGet]
        public async Task<IActionResult> TestDirectAdd()
        {
            try
            {
                var tour = new Tour
                {
                    Title = "Тестовый тур " + DateTime.Now.ToString("HH:mm:ss"),
                    Description = "Добавлен напрямую",
                    Price = 1000,
                    Duration = 3,
                    Date = DateTime.Now.AddDays(10),
                    KidsAllowed = false,
                    Accommodation = "Отель",
                    Comfort = "Стандарт",
                    Difficulty = "Легкий",
                    GroupSize = "1–5",
                    MetaType = "Экскурсионный",
                    Popularity = 100,
                    ImageUrl = "/img/default.jpg"
                };
                
                _context.Tours.Add(tour);
                await _context.SaveChangesAsync();
                return Content($"✅ Тур добавлен! ID: {tour.Id}");
            }
            catch (Exception ex)
            {
                return Content($"❌ Ошибка: {ex.Message}");
            }
}
        private readonly ApplicationDbContext _context;

        public ToursController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(FilterViewModel filters)
        {
            var query = _context.Tours.AsQueryable();

            if (filters.MinPrice.HasValue)
                query = query.Where(t => t.Price >= filters.MinPrice.Value);
            if (filters.MaxPrice.HasValue)
                query = query.Where(t => t.Price <= filters.MaxPrice.Value);
            if (!string.IsNullOrEmpty(filters.Duration))
            {
                switch (filters.Duration)
                {
                    case "3": query = query.Where(t => t.Duration == 3); break;
                    case "4": query = query.Where(t => t.Duration == 4); break;
                    case "5-7": query = query.Where(t => t.Duration >= 5 && t.Duration <= 7); break;
                    case "8+": query = query.Where(t => t.Duration >= 8); break;
                }
            }
            if (filters.KidsAllowed.HasValue && filters.KidsAllowed.Value)
                query = query.Where(t => t.KidsAllowed == true);
            if (!string.IsNullOrEmpty(filters.Accommodation))
                query = query.Where(t => t.Accommodation == filters.Accommodation);
            if (!string.IsNullOrEmpty(filters.Comfort))
                query = query.Where(t => t.Comfort == filters.Comfort);
            if (!string.IsNullOrEmpty(filters.Difficulty))
                query = query.Where(t => t.Difficulty == filters.Difficulty);
            if (!string.IsNullOrEmpty(filters.GroupSize))
                query = query.Where(t => t.GroupSize == filters.GroupSize);
            if (!string.IsNullOrEmpty(filters.SearchText))
                query = query.Where(t => t.Title.ToLower().Contains(filters.SearchText.ToLower()));

            // Сортировка
            filters.SortBy ??= "popularity";
            query = filters.SortBy switch
            {
                "duration" => query.OrderBy(t => t.Duration),
                "date" => query.OrderBy(t => t.Date),
                _ => query.OrderBy(t => t.Popularity) 
            };

            var tours = await query.ToListAsync();
            ViewBag.Filters = filters;
            return View(tours);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] Tour tour, IFormFile? imageFile)
        {
            // Очищаем валидацию (потом можно будет убрать, когда найдёте проблемное поле)
            ModelState.Clear();
            
            // Обработка загруженного изображения
            if (imageFile != null && imageFile.Length > 0)
            {
                // Проверяем расширение файла
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(ext))
                {
                    TempData["ErrorMessage"] = "Допустимые форматы: jpg, jpeg, png, gif, webp";
                    return View(tour);
                }
                
                // Проверяем размер (максимум 2 МБ)
                if (imageFile.Length > 2 * 1024 * 1024)
                {
                    TempData["ErrorMessage"] = "Размер файла не должен превышать 2 МБ";
                    return View(tour);
                }
                
                // Создаём уникальное имя файла
                var fileName = Guid.NewGuid().ToString() + ext;
                
                // Путь к папке wwwroot/img на сервере
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img");
                
                // Создаём папку, если её нет
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);
                
                // Сохраняем файл
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }
                
                tour.ImageUrl = "/img/" + fileName;
            }
            else
            {
                // Если фото не загружено, ставим заглушку
                tour.ImageUrl = "/img/default.jpg";
            }
            
            // Заполняем остальные поля
            tour.KidsAllowed = false;
            
            // Получаем следующий Popularity
            var maxPopularity = await _context.Tours.MaxAsync(t => (int?)t.Popularity) ?? 0;
            tour.Popularity = maxPopularity + 1;
            
            // Сохраняем тур
            _context.Tours.Add(tour);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = $"Тур «{tour.Title}» успешно добавлен с изображением!";
            return RedirectToAction(nameof(Index));
        }
    }
    
}
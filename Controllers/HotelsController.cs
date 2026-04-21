using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyTourSite.Data;
using MyTourSite.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MyTourSite.Controllers
{
    public class HotelsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HotelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hotels = await _context.Hotels.ToListAsync();
            return View(hotels);
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableRooms(int hotelId, DateTime checkin, int nights, int guests)
        {
            var rooms = await _context.Rooms
                .Where(r => r.HotelId == hotelId && r.Capacity >= guests)
                .Select(r => new
                {
                    r.Id,
                    r.Type,
                    r.Description,
                    r.PricePerNight,
                    r.ImageUrl,
                    r.Capacity,
                    r.Features,
                    TotalPrice = r.PricePerNight * nights,
                    CheckinDate = checkin.ToString("yyyy-MM-dd"),
                    Nights = nights,
                    Guests = guests
                })
                .ToListAsync();
            return Json(rooms);
        }

        [HttpPost]
        public async Task<IActionResult> BookRoom(int roomId, DateTime checkin, int nights, int guests,
                                                  string guestName, string phone, string email, string? comment)
        {
            try
            {
                var room = await _context.Rooms.FindAsync(roomId);
                if (room == null)
                    return Json(new { success = false, message = "Номер не найден." });

                var booking = new Booking
                {
                    EntityType = "HotelRoom",
                    EntityId = roomId,
                    GuestName = guestName,
                    Phone = phone,
                    Email = email,
                    CheckInDate = checkin,
                    Nights = nights,
                    Adults = guests,
                    Children = 0,
                    TotalPrice = room.PricePerNight * nights,
                    Comment = comment ?? "",
                    CreatedAt = DateTime.Now,
                    Status = "New"
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = $"Номер «{room.Type}» успешно забронирован!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ошибка: " + ex.Message });
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using MyTourSite.Data;
using MyTourSite.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MyTourSite.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Excursion(int id)
        {
            var excursion = _context.Excursions.Find(id);
            if (excursion == null) return NotFound();
            return View(excursion);
        }

        [HttpPost]
        public async Task<IActionResult> Excursion(int id, Booking booking, int adults, int children, string date)
        {
            booking.EntityType = "Excursion";
            booking.EntityId = id;
            booking.Adults = adults;
            booking.Children = children;
            booking.CreatedAt = DateTime.Now;
            booking.Status = "New";
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return RedirectToAction("Success");
        }

        [HttpGet]
        public IActionResult Room(int hotelId, int roomId, DateTime checkin, int nights, int guests)
        {
            var room = _context.Rooms.Find(roomId);
            if (room == null) return NotFound();
            var hotel = _context.Hotels.Find(hotelId);
            if (hotel == null) return NotFound();

            var totalPrice = room.PricePerNight * nights;
            ViewBag.Hotel = hotel;
            ViewBag.Checkin = checkin.ToString("yyyy-MM-dd");
            ViewBag.Nights = nights;
            ViewBag.Guests = guests;
            ViewBag.TotalPrice = totalPrice;
            return View(room);
        }

        [HttpPost]
        public async Task<IActionResult> Room(Booking booking, int roomId, int hotelId, DateTime checkin, int nights, int guests)
        {
            booking.EntityType = "HotelRoom";
            booking.EntityId = roomId;
            booking.CheckInDate = checkin;
            booking.CheckOutDate = checkin.AddDays(nights);
            booking.Nights = nights;
            booking.Adults = guests;
            booking.Children = 0; // можно добавить поле в форму
            booking.CreatedAt = DateTime.Now;
            booking.Status = "New";

            var room = _context.Rooms.Find(roomId);
            if (room != null)
                booking.TotalPrice = room.PricePerNight * nights;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
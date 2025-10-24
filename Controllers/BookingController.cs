using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using NightClub.Data;
using NightClub.Models;
using Microsoft.AspNetCore.Identity;
using System.Linq;

namespace NightClub.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public BookingController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ========================
        // ДЛЯ ПОЛЬЗОВАТЕЛЕЙ
        // ========================

        [Authorize(Roles = "User")]
        public IActionResult Index() => View();

        [Authorize(Roles = "User")]
        [HttpPost]
        public IActionResult Confirm(int TableNumber)
        {
            // Проверяем, занят ли столик
            bool isBooked = _context.Bookings.Any(b => b.TableNumber == TableNumber);

            if (isBooked)
            {
                // Если забронирован, показываем сообщение об ошибке
                ViewData["ErrorMessage"] = "Этот столик уже забронирован. Пожалуйста, выберите другой.";
                return View("Index");
            }

            var user = _userManager.GetUserAsync(User).Result;
            _context.Bookings.Add(new Booking
            {
                TableNumber = TableNumber,
                UserEmail = user.Email
            });
            _context.SaveChanges();
            return View("Confirm");
        }

        // ========================
        // ДЛЯ АДМИНА И РАБОТНИКА
        // ========================

        [Authorize(Roles = "Worker,Admin")]
        public IActionResult Active()
        {
            var bookings = _context.Bookings.ToList();
            return View("Active", bookings);
        }

        [Authorize(Roles = "Worker,Admin")]
        [HttpPost]
        public IActionResult Cancel(int id)
        {
            var booking = _context.Bookings.Find(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                _context.SaveChanges();
            }
            return RedirectToAction("Active");
        }
    }
}

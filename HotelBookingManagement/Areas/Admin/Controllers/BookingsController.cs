using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Areas.Admin.Controllers
{
    // The admin sees all bookings with their cancellation risk
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        // GET: /Admin/Bookings
        public async Task<IActionResult> Index()
        {
            List<Booking> bookings = await _bookingService.GetAllAsync();
            return View(bookings);
        }

        // POST: /Admin/Bookings/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            bool cancelled = await _bookingService.CancelByAdminAsync(id);
            if (cancelled)
            {
                TempData["Message"] = "Booking #" + id + " was cancelled.";
            }
            else
            {
                TempData["Error"] = "Booking #" + id + " cannot be cancelled.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
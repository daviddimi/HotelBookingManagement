using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using HotelBookingManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Controllers
{
    // Booking a room; guests are sent to the login page first
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsController(IBookingService bookingService, UserManager<ApplicationUser> userManager)
        {
            _bookingService = bookingService;
            _userManager = userManager;
        }

        // GET: /Bookings (My bookings)
        public async Task<IActionResult> Index()
        {
            string? userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            List<Booking> bookings = await _bookingService.GetAllForUserAsync(userId);
            return View(bookings);
        }

        // GET: /Bookings/Create?hotelId=1&roomTypeId=2&checkIn=2026-12-20&checkOut=2026-12-22&adults=2
        public async Task<IActionResult> Create(int hotelId, int roomTypeId, DateTime? checkIn, DateTime? checkOut, int adults = 1)
        {
            // Without dates there is nothing to book, so go back to the hotel
            if (checkIn == null || checkOut == null)
            {
                return RedirectToAction("Details", "Hotels", new { id = hotelId });
            }

            BookingCreateViewModel model = new BookingCreateViewModel();
            model.HotelId = hotelId;
            model.RoomTypeId = roomTypeId;
            model.CheckIn = checkIn;
            model.CheckOut = checkOut;
            model.Adults = adults;

            bool found = await _bookingService.FillDetailsAsync(model);
            if (found == false)
            {
                return NotFound();
            }

            return View(model);
        }


        // POST: /Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingCreateViewModel model)
        {
            // Load the real names and prices again, the form values are not trusted
            bool found = await _bookingService.FillDetailsAsync(model);
            if (found == false)
            {
                return NotFound();
            }

            if (model.Adults + model.Children > model.Capacity)
            {
                ModelState.AddModelError(nameof(model.Adults), "A " + model.RoomTypeName + " sleeps at most " + model.Capacity + " guests.");
            }

            if (ModelState.IsValid == false)
            {
                return View(model);
            }

            string? userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            Booking? booking = await _bookingService.CreateAsync(model, userId);
            if (booking == null)
            {
                ModelState.AddModelError(string.Empty, "Sorry, this room type is no longer free for these dates. Please choose other dates or another room.");
                return View(model);
            }

            // Redirect, so refreshing the page does not book the room twice
            return RedirectToAction(nameof(Confirmation), new { id = booking.Id });
        }

        // GET: /Bookings/Confirmation/5
        public async Task<IActionResult> Confirmation(int id)
        {
            string? userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            // Only the owner can see the booking, others get 404
            Booking? booking = await _bookingService.GetForUserAsync(id, userId);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }


        // POST: /Bookings/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            string? userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            bool cancelled = await _bookingService.CancelAsync(id, userId);
            if (cancelled)
            {
                TempData["Message"] = "Booking #" + id + " was cancelled.";
            }
            else
            {
                TempData["Error"] = "This booking cannot be cancelled.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
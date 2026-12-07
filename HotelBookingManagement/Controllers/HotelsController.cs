using HotelBookingManagement.Services;
using HotelBookingManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using HotelBookingManagement.Models;
using Microsoft.AspNetCore.Identity;

namespace HotelBookingManagement.Controllers
{
    // Public hotel pages, open for everyone (guests too)
    public class HotelsController : Controller
    {
        private readonly IHotelService _hotelService;
        private readonly IReviewService _reviewService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HotelsController(IHotelService hotelService, IReviewService reviewService, UserManager<ApplicationUser> userManager)
        {
            _hotelService = hotelService;
            _reviewService = reviewService;
            _userManager = userManager;
        }

        // GET: /Hotels?City=Sofia&CheckIn=2026-12-20&CheckOut=2026-12-22&Guests=2
        public async Task<IActionResult> Index(HotelSearchViewModel search)
        {
            HotelListViewModel model = new HotelListViewModel();
            model.Search = search;

            if (ModelState.IsValid)
            {
                model.Hotels = await _hotelService.SearchAsync(search);
            }

            return View(model);
        }


        // GET: /Hotels/Details/5?CheckIn=2026-12-20&CheckOut=2026-12-22&Guests=2
        public async Task<IActionResult> Details(int id, HotelSearchViewModel search)
        {
            Hotel? hotel = await _hotelService.GetDetailsAsync(id);
            if (hotel == null)
            {
                return NotFound();
            }

            HotelDetailsViewModel model = new HotelDetailsViewModel();
            model.Hotel = hotel;
            model.Search = search;

            if (ModelState.IsValid)
            {
                model.Offers = await _hotelService.GetRoomOffersAsync(id, search);
            }

            // Only a logged-in guest who booked this hotel sees the review form
            model.NewReview.HotelId = id;
            string? userId = _userManager.GetUserId(User);
            if (userId != null)
            {
                model.CanReview = await _reviewService.CanReviewAsync(id, userId);
            }

            return View(model);
        }
    }
}
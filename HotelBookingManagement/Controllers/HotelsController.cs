using HotelBookingManagement.Services;
using HotelBookingManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Controllers
{
    // Public hotel pages, open for everyone (guests too)
    public class HotelsController : Controller
    {
        private readonly IHotelService _hotelService;

        public HotelsController(IHotelService hotelService)
        {
            _hotelService = hotelService;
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
    }
}
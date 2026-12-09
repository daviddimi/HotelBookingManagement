using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HotelBookingManagement.Controllers
{
    // Public pages: home, about, privacy and the error pages
    public class HomeController : Controller
    {
        private readonly IHotelService _hotelService;

        public HomeController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        public async Task<IActionResult> Index()
        {
            // The 3 highest-rated hotels for the home page
            List<Hotel> hotels = await _hotelService.GetTopRatedAsync(3);
            return View(hotels);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // GET: /Home/HttpError/404 (Program.cs sends empty error responses here)
        public IActionResult HttpError(int id)
        {
            return View(id);
        }
    }
}
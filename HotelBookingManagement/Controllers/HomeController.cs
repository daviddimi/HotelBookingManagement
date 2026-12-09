using HotelBookingManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using HotelBookingManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Controllers
{
    public class HomeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            // The 3 highest-rated hotels for the home page
            var hotels = await _context.Hotels
                .OrderByDescending(h => h.Stars)
                .Take(3)
                .ToListAsync();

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

        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
    }
}

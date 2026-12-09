using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class HotelsController : Controller
    {
        private readonly IHotelService _hotelService;
        private readonly IAmenityService _amenityService;

        public HotelsController(IHotelService hotelService, IAmenityService amenityService)
        {
            _hotelService = hotelService;
            _amenityService = amenityService;
        }

        // GET: Admin/Hotels
        public async Task<IActionResult> Index()
        {
            List<Hotel> hotels = await _hotelService.GetAllAsync();
            return View(hotels);
        }

        // GET: Admin/Hotels/Details/5
        public async Task<IActionResult> Details(int id)
        {
            Hotel? hotel = await _hotelService.GetDetailsAsync(id);
            if (hotel == null)
            {
                return NotFound();
            }

            return View(hotel);
        }

        // GET: Admin/Hotels/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Amenities = await _amenityService.GetAllAsync();
            return View();
        }

        // POST: Admin/Hotels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,City,Address,Stars,Description")] Hotel hotel, int[] selectedAmenities)
        {
            if (ModelState.IsValid == false)
            {
                return await ShowFormAgainAsync(hotel, selectedAmenities);
            }

            await _hotelService.CreateAsync(hotel, selectedAmenities);
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Hotels/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            Hotel? hotel = await _hotelService.GetDetailsAsync(id);
            if (hotel == null)
            {
                return NotFound();
            }

            ViewBag.Amenities = await _amenityService.GetAllAsync();
            return View(hotel);
        }

        // POST: Admin/Hotels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,City,Address,Stars,Description")] Hotel hotel, int[] selectedAmenities)
        {
            if (id != hotel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid == false)
            {
                return await ShowFormAgainAsync(hotel, selectedAmenities);
            }

            bool updated = await _hotelService.UpdateAsync(hotel, selectedAmenities);
            if (updated == false)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Hotels/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            Hotel? hotel = await _hotelService.GetDetailsAsync(id);
            if (hotel == null)
            {
                return NotFound();
            }

            return View(hotel);
        }

        // POST: Admin/Hotels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted = await _hotelService.DeleteAsync(id);
            if (deleted == false)
            {
                TempData["Error"] = "This hotel has rooms with bookings and cannot be deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Shows the form again with the amenities the admin had ticked
        private async Task<IActionResult> ShowFormAgainAsync(Hotel hotel, int[] selectedAmenities)
        {
            List<Amenity> allAmenities = await _amenityService.GetAllAsync();
            ViewBag.Amenities = allAmenities;
            hotel.Amenities = allAmenities.Where(a => selectedAmenities.Contains(a.Id)).ToList();
            return View(hotel);
        }
    }
}
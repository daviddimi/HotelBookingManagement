using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class AmenitiesController : Controller
    {
        private readonly IAmenityService _amenityService;

        public AmenitiesController(IAmenityService amenityService)
        {
            _amenityService = amenityService;
        }

        // GET: Admin/Amenities
        public async Task<IActionResult> Index()
        {
            List<Amenity> amenities = await _amenityService.GetAllAsync();
            return View(amenities);
        }

        // GET: Admin/Amenities/Details/5
        public async Task<IActionResult> Details(int id)
        {
            Amenity? amenity = await _amenityService.GetByIdAsync(id);
            if (amenity == null)
            {
                return NotFound();
            }

            return View(amenity);
        }

        // GET: Admin/Amenities/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Amenities/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Amenity amenity)
        {
            if (ModelState.IsValid == false)
            {
                return View(amenity);
            }

            await _amenityService.CreateAsync(amenity);
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Amenities/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            Amenity? amenity = await _amenityService.GetByIdAsync(id);
            if (amenity == null)
            {
                return NotFound();
            }

            return View(amenity);
        }

        // POST: Admin/Amenities/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Amenity amenity)
        {
            if (id != amenity.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid == false)
            {
                return View(amenity);
            }

            bool updated = await _amenityService.UpdateAsync(amenity);
            if (updated == false)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Amenities/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            Amenity? amenity = await _amenityService.GetByIdAsync(id);
            if (amenity == null)
            {
                return NotFound();
            }

            return View(amenity);
        }

        // POST: Admin/Amenities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _amenityService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
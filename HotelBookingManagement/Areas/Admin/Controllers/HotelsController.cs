
using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class HotelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: HOTELS
        public async Task<IActionResult> Index()
        {
            return View(await _context.Hotels.ToListAsync());
        }

        // GET: HOTELS/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Hotel? hotel = await _context.Hotels
                    .Include(h => h.Amenities)
                    .FirstOrDefaultAsync(m => m.Id == id);
            if (hotel == null)
            {
                return NotFound();
            }

            return View(hotel);
        }

        // GET: HOTELS/Create
        // GET: Admin/Hotels/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Amenities = await _context.Amenities.ToListAsync();
            return View();
        }

        // POST: Admin/Hotels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,City,Address,Stars,Description")] Hotel hotel, int[] selectedAmenities)
        {
            if (ModelState.IsValid)
            {
                hotel.Amenities = await _context.Amenities
                    .Where(a => selectedAmenities.Contains(a.Id))
                    .ToListAsync();

                _context.Add(hotel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Amenities = await _context.Amenities.ToListAsync();
            return View(hotel);
        }

        // GET: Admin/Hotels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            Hotel? hotel = await _context.Hotels
                .Include(h => h.Amenities)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null) return NotFound();

            ViewBag.Amenities = await _context.Amenities.ToListAsync();
            return View(hotel);
        }

        // POST: Admin/Hotels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,City,Address,Stars,Description")] Hotel hotel, int[] selectedAmenities)
        {
            if (id != hotel.Id) return NotFound();

            List<Amenity> allAmenities = await _context.Amenities.ToListAsync();

            if (ModelState.IsValid)
            {
                Hotel? hotelToUpdate = await _context.Hotels
                    .Include(h => h.Amenities)
                    .FirstOrDefaultAsync(h => h.Id == id);

                if (hotelToUpdate == null) return NotFound();

                hotelToUpdate.Name = hotel.Name;
                hotelToUpdate.City = hotel.City;
                hotelToUpdate.Address = hotel.Address;
                hotelToUpdate.Stars = hotel.Stars;
                hotelToUpdate.Description = hotel.Description;
                hotelToUpdate.Amenities = allAmenities
                    .Where(a => selectedAmenities.Contains(a.Id))
                    .ToList();

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Amenities = allAmenities;
            hotel.Amenities = allAmenities.Where(a => selectedAmenities.Contains(a.Id)).ToList();
            return View(hotel);
        }

        // GET: HOTELS/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hotel == null)
            {
                return NotFound();
            }

            return View(hotel);
        }

        // POST: HOTELS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel != null)
            {
                _context.Hotels.Remove(hotel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HotelExists(int? id)
        {
            return _context.Hotels.Any(e => e.Id == id);
        }
    }
}
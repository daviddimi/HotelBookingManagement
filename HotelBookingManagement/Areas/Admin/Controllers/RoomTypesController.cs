using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class RoomTypesController : Controller
    {
        private readonly IRoomTypeService _roomTypeService;

        public RoomTypesController(IRoomTypeService roomTypeService)
        {
            _roomTypeService = roomTypeService;
        }

        // GET: Admin/RoomTypes
        public async Task<IActionResult> Index()
        {
            List<RoomType> roomTypes = await _roomTypeService.GetAllAsync();
            return View(roomTypes);
        }

        // GET: Admin/RoomTypes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            RoomType? roomType = await _roomTypeService.GetByIdAsync(id);
            if (roomType == null)
            {
                return NotFound();
            }

            return View(roomType);
        }

        // GET: Admin/RoomTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/RoomTypes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Capacity,BasePricePerNight")] RoomType roomType)
        {
            if (ModelState.IsValid == false)
            {
                return View(roomType);
            }

            await _roomTypeService.CreateAsync(roomType);
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/RoomTypes/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            RoomType? roomType = await _roomTypeService.GetByIdAsync(id);
            if (roomType == null)
            {
                return NotFound();
            }

            return View(roomType);
        }

        // POST: Admin/RoomTypes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Capacity,BasePricePerNight")] RoomType roomType)
        {
            if (id != roomType.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid == false)
            {
                return View(roomType);
            }

            bool updated = await _roomTypeService.UpdateAsync(roomType);
            if (updated == false)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/RoomTypes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            RoomType? roomType = await _roomTypeService.GetByIdAsync(id);
            if (roomType == null)
            {
                return NotFound();
            }

            return View(roomType);
        }

        // POST: Admin/RoomTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted = await _roomTypeService.DeleteAsync(id);
            if (deleted == false)
            {
                TempData["Error"] = "Rooms of this type have bookings, so it cannot be deleted.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
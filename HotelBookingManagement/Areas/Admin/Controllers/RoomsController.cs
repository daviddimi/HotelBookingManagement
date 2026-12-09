using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelBookingManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class RoomsController : Controller
    {
        private readonly IRoomService _roomService;
        private readonly IHotelService _hotelService;
        private readonly IRoomTypeService _roomTypeService;

        public RoomsController(IRoomService roomService, IHotelService hotelService, IRoomTypeService roomTypeService)
        {
            _roomService = roomService;
            _hotelService = hotelService;
            _roomTypeService = roomTypeService;
        }

        // GET: Admin/Rooms
        public async Task<IActionResult> Index()
        {
            List<Room> rooms = await _roomService.GetAllAsync();
            return View(rooms);
        }

        // GET: Admin/Rooms/Details/5
        public async Task<IActionResult> Details(int id)
        {
            Room? room = await _roomService.GetDetailsAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // GET: Admin/Rooms/Create
        public async Task<IActionResult> Create()
        {
            await FillDropdownsAsync(null);
            return View();
        }

        // POST: Admin/Rooms/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RoomNumber,Floor,IsAvailable,HotelId,RoomTypeId")] Room room)
        {
            // The form only posts the IDs, so ignore the navigation objects in validation
            ModelState.Remove("Hotel");
            ModelState.Remove("RoomType");

            if (ModelState.IsValid == false)
            {
                await FillDropdownsAsync(room);
                return View(room);
            }

            await _roomService.CreateAsync(room);
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Rooms/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            Room? room = await _roomService.GetDetailsAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            await FillDropdownsAsync(room);
            return View(room);
        }

        // POST: Admin/Rooms/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RoomNumber,Floor,IsAvailable,HotelId,RoomTypeId")] Room room)
        {
            if (id != room.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Hotel");
            ModelState.Remove("RoomType");

            if (ModelState.IsValid == false)
            {
                await FillDropdownsAsync(room);
                return View(room);
            }

            bool updated = await _roomService.UpdateAsync(room);
            if (updated == false)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Rooms/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            Room? room = await _roomService.GetDetailsAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // POST: Admin/Rooms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted = await _roomService.DeleteAsync(id);
            if (deleted == false)
            {
                TempData["Error"] = "This room has bookings and cannot be deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Fills the hotel and room type dropdowns; room is null on an empty form
        private async Task FillDropdownsAsync(Room? room)
        {
            List<Hotel> hotels = await _hotelService.GetAllAsync();
            List<RoomType> roomTypes = await _roomTypeService.GetAllAsync();

            ViewData["HotelId"] = new SelectList(hotels, "Id", "Name", room?.HotelId);
            ViewData["RoomTypeId"] = new SelectList(roomTypes, "Id", "Name", room?.RoomTypeId);
        }
    }
}
using HotelBookingManagement.Services;
using HotelBookingManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Areas.Admin.Controllers
{
    // The admin sees who is registered and how active they are
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: /Admin/Users
        public async Task<IActionResult> Index()
        {
            List<UserListItemViewModel> users = await _userService.GetAllAsync();
            return View(users);
        }
    }
}
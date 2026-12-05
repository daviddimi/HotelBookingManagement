using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using HotelBookingManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Controllers
{
    // Booking cancellation predictions, only for logged-in users
    [Authorize]
    public class PredictionsController : Controller
    {
        private readonly IPredictionService _predictionService;
        private readonly UserManager<ApplicationUser> _userManager;

        public PredictionsController(IPredictionService predictionService, UserManager<ApplicationUser> userManager)
        {
            _predictionService = predictionService;
            _userManager = userManager;
        }

        // GET: /Predictions
        public IActionResult Index()
        {
            ViewData["ModelReady"] = _predictionService.IsModelReady();
            return View(new PredictionInputViewModel());
        }

        // POST: /Predictions
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PredictionInputViewModel input)
        {
            bool modelReady = _predictionService.IsModelReady();
            if (modelReady == false || ModelState.IsValid == false)
            {
                ViewData["ModelReady"] = modelReady;
                return View(input);
            }

            string? userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            PredictionHistory prediction = await _predictionService.PredictAsync(input, userId);

            // Redirect, so refreshing the page does not save the same prediction again
            return RedirectToAction(nameof(Result), new { id = prediction.Id });
        }

        // GET: /Predictions/Result/5
        public async Task<IActionResult> Result(int id)
        {
            PredictionHistory? prediction = await _predictionService.GetByIdAsync(id);
            if (prediction == null)
            {
                return NotFound();
            }

            // A user sees only their own predictions, the admin sees all
            bool isOwner = prediction.UserId == _userManager.GetUserId(User);
            if (isOwner == false && User.IsInRole("Administrator") == false)
            {
                return NotFound();
            }

            return View(prediction);
        }

        // GET: /Predictions/History
        public async Task<IActionResult> History()
        {
            string? userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            List<PredictionHistory> predictions = await _predictionService.GetForUserAsync(userId);
            return View(predictions);
        }
    }
}
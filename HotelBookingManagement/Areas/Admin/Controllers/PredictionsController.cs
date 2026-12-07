using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using HotelBookingManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Areas.Admin.Controllers
{
    // Cancellation predictions are a tool for the hotel, so only the admin uses them
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class PredictionsController : Controller
    {
        private readonly IPredictionService _predictionService;
        private readonly UserManager<ApplicationUser> _userManager;

        public PredictionsController(IPredictionService predictionService, UserManager<ApplicationUser> userManager)
        {
            _predictionService = predictionService;
            _userManager = userManager;
        }

        // GET: /Admin/Predictions
        public async Task<IActionResult> Index()
        {
            List<PredictionHistory> predictions = await _predictionService.GetAllAsync();
            return View(predictions);
        }

        // GET: /Admin/Predictions/Details/5
        public async Task<IActionResult> Details(int id)
        {
            PredictionHistory? prediction = await _predictionService.GetByIdAsync(id);
            if (prediction == null)
            {
                return NotFound();
            }

            return View(prediction);
        }

        // GET: /Admin/Predictions/Create
        public IActionResult Create()
        {
            ViewData["ModelReady"] = _predictionService.IsModelReady();
            return View(new PredictionInputViewModel());
        }

        // POST: /Admin/Predictions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PredictionInputViewModel input)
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
            return RedirectToAction(nameof(Details), new { id = prediction.Id });
        }
    }
}
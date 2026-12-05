using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Areas.Admin.Controllers
{
    // The admin sees the predictions of all users
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class PredictionsController : Controller
    {
        private readonly IPredictionService _predictionService;

        public PredictionsController(IPredictionService predictionService)
        {
            _predictionService = predictionService;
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
    }
}
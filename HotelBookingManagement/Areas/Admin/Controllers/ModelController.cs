using HotelBookingManagement.ML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class ModelController : Controller
    {
        private readonly IModelTrainerService _trainer;

        public ModelController(IModelTrainerService trainer)
        {
            _trainer = trainer;
        }

        // GET: Admin/Model - shows the metrics of the last training
        public IActionResult Index()
        {
            ModelMetrics? metrics = _trainer.GetLastMetrics();
            return View(metrics);
        }

        // POST: Admin/Model/Retrain - trains again from the HistoricalBookings table
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Retrain()
        {
            await _trainer.TrainAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
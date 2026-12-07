using HotelBookingManagement.Models;
using HotelBookingManagement.Services;
using HotelBookingManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HotelBookingManagement.Controllers
{
    // Reviews are sent with AJAX from the hotel page
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewsController(IReviewService reviewService, UserManager<ApplicationUser> userManager)
        {
            _reviewService = reviewService;
            _userManager = userManager;
        }

        // POST: /Reviews/Create (AJAX)
        // Success: the new review as HTML. Error: 400 with { errors: [...] } as JSON.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewCreateViewModel model)
        {
            if (ModelState.IsValid == false)
            {
                List<string> errors = new List<string>();
                foreach (ModelStateEntry entry in ModelState.Values)
                {
                    foreach (ModelError error in entry.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }

                return BadRequest(new { errors = errors });
            }

            string? userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            bool canReview = await _reviewService.CanReviewAsync(model.HotelId, userId);
            if (canReview == false)
            {
                return BadRequest(new { errors = new[] { "You can review a hotel once, after you have booked it." } });
            }

            Review review = await _reviewService.CreateAsync(model, userId);
            return PartialView("_ReviewItem", review);
        }
    }
}
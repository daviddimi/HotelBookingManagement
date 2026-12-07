using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _context;

        public ReviewService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CanReviewAsync(int hotelId, string userId)
        {
            bool hasBooking = await _context.Bookings
                .AnyAsync(b => b.UserId == userId && b.Room.HotelId == hotelId && b.Status != BookingStatus.Cancelled);

            bool hasReview = await _context.Reviews
                .AnyAsync(r => r.UserId == userId && r.HotelId == hotelId);

            return hasBooking && hasReview == false;
        }

        public async Task<Review> CreateAsync(ReviewCreateViewModel model, string userId)
        {
            Review review = new Review();
            review.HotelId = model.HotelId;
            review.UserId = userId;
            review.Rating = model.Rating;
            review.Comment = model.Comment.Trim();
            review.CreatedOn = DateTime.UtcNow;

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            // The partial view shows the author's name, so load the user
            await _context.Entry(review).Reference(r => r.User).LoadAsync();
            return review;
        }
    }
}
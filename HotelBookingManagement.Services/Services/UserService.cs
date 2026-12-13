using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserListItemViewModel>> GetAllAsync()
        {
            // One query: EF turns the counts into SQL COUNT, so the bookings are not loaded
            List<UserListItemViewModel> users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.Email)
                .Select(u => new UserListItemViewModel
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email ?? string.Empty,
                    BookingsCount = u.Bookings.Count,
                    CancelledCount = u.Bookings.Count(b => b.Status == BookingStatus.Cancelled),
                    ReviewsCount = u.Reviews.Count
                })
                .ToListAsync();

            // Identity keeps roles in two tables: Roles and UserRoles (which user has which role)
            List<IdentityRole> roles = await _context.Roles.AsNoTracking().ToListAsync();
            List<IdentityUserRole<string>> userRoles = await _context.UserRoles.AsNoTracking().ToListAsync();

            foreach (UserListItemViewModel user in users)
            {
                foreach (IdentityUserRole<string> userRole in userRoles.Where(ur => ur.UserId == user.Id))
                {
                    IdentityRole? role = roles.FirstOrDefault(r => r.Id == userRole.RoleId);
                    if (role != null && role.Name != null)
                    {
                        user.Roles.Add(role.Name);
                    }
                }
            }

            return users;
        }
    }
}
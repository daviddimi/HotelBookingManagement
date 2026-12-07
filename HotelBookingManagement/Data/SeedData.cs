using HotelBookingManagement.Models;
using Microsoft.AspNetCore.Identity;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            UserManager<ApplicationUser> userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            await SeedRolesAsync(roleManager);
            await SeedAdminAsync(userManager);

            ApplicationDbContext context = services.GetRequiredService<ApplicationDbContext>();
            string contentRoot = services.GetRequiredService<IWebHostEnvironment>().ContentRootPath;

            await SeedHistoricalBookingsAsync(context, contentRoot);

            await DemoData.SeedAsync(context, userManager);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Administrator", "User" };

            foreach (string role in roles)
            {
                bool roleExists = await roleManager.RoleExistsAsync(role);

                if (roleExists == false)
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
        private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager)
        {
            string adminEmail = "admin@hotel.local";
            string adminPassword = "Admin123!";

            ApplicationUser? admin = await userManager.FindByEmailAsync(adminEmail);

            // Create the admin account only the first time
            if (admin == null)
            {
                admin = new ApplicationUser();
                admin.UserName = adminEmail;
                admin.Email = adminEmail;
                admin.FirstName = "Admin";
                admin.LastName = "User";
                admin.EmailConfirmed = true;

                IdentityResult result = await userManager.CreateAsync(admin, adminPassword);
                if (result.Succeeded == false)
                {
                    return;
                }
            }

            // The admin has both roles. Checked on every start, so an existing admin also gets a missing role.
            string[] adminRoles = { "Administrator", "User" };
            foreach (string role in adminRoles)
            {
                bool hasRole = await userManager.IsInRoleAsync(admin, role);
                if (hasRole == false)
                {
                    await userManager.AddToRoleAsync(admin, role);
                }
            }
        }

        private static async Task SeedHistoricalBookingsAsync(ApplicationDbContext context, string contentRoot)
        {
            // Do nothing if the table already has data
            bool hasData = await context.HistoricalBookings.AnyAsync();
            if (hasData)
            {
                return;
            }

            string path = Path.Combine(contentRoot, "Data", "Seed", "hotel_bookings.csv");
            if (File.Exists(path) == false)
            {
                return;
            }

            string[] lines = await File.ReadAllLinesAsync(path);
            List<HistoricalBooking> rows = new List<HistoricalBooking>();

            // Line 0 is the header. We take every 20th row (about 6,000 rows).
            for (int i = 1; i < lines.Length; i += 20)
            {
                string[] c = lines[i].Split(',');

                // A valid row has exactly 32 columns
                if (c.Length != 32)
                {
                    continue;
                }

                HistoricalBooking booking = new HistoricalBooking();
                booking.HotelType = c[0];
                booking.IsCanceled = c[1] == "1";
                booking.LeadTime = ToInt(c[2]);
                booking.StaysInWeekendNights = ToInt(c[7]);
                booking.StaysInWeekNights = ToInt(c[8]);
                booking.Adults = ToInt(c[9]);
                booking.Children = ToInt(c[10]);
                booking.MarketSegment = c[14];
                booking.IsRepeatedGuest = c[16] == "1";
                booking.PreviousCancellations = ToInt(c[17]);
                booking.DepositType = c[22];
                booking.Adr = decimal.Parse(c[27], CultureInfo.InvariantCulture);
                booking.TotalOfSpecialRequests = ToInt(c[29]);

                rows.Add(booking);
            }

            context.HistoricalBookings.AddRange(rows);
            await context.SaveChangesAsync();
        }
        private static int ToInt(string text)
        {
            int result;
            if (int.TryParse(text, out result))
            {
                return result;
            }
            return 0;
        }
    }
}

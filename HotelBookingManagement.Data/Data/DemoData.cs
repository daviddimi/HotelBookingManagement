using HotelBookingManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Data
{
    // Demo data so every feature can be tried right away: a demo user, amenities,
    // room types, hotels with rooms, and a few reviews.
    // Every item is added only if it is missing, so running this again changes nothing.
    public static class DemoData
    {
        public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            ApplicationUser? demoUser = await SeedDemoUserAsync(userManager);

            await AddAmenityIfMissingAsync(context, "Free Wi-Fi");
            await AddAmenityIfMissingAsync(context, "Swimming Pool");
            await AddAmenityIfMissingAsync(context, "Spa");
            await AddAmenityIfMissingAsync(context, "Parking");
            await AddAmenityIfMissingAsync(context, "Breakfast");
            await AddAmenityIfMissingAsync(context, "Gym");
            await AddAmenityIfMissingAsync(context, "Restaurant");
            await AddAmenityIfMissingAsync(context, "Airport Shuttle");

            await AddRoomTypeIfMissingAsync(context, "Single", 1, 60m);
            await AddRoomTypeIfMissingAsync(context, "Double", 2, 90m);
            await AddRoomTypeIfMissingAsync(context, "Twin", 2, 85m);
            await AddRoomTypeIfMissingAsync(context, "Family Room", 4, 150m);
            await AddRoomTypeIfMissingAsync(context, "Suite", 3, 220m);
            await context.SaveChangesAsync();

            await AddHotelIfMissingAsync(context, demoUser,
                "Innora Sofia Center", "Sofia", "12 Vitosha Blvd", 5,
                "A modern hotel in the heart of Sofia, a few steps from the main shopping street.",
                new[] { "Free Wi-Fi", "Spa", "Gym", "Restaurant", "Airport Shuttle" },
                new[] { "Single", "Double", "Suite" },
                5, "Great location and very friendly staff. The room was spotless.");

            await AddHotelIfMissingAsync(context, demoUser,
                "Vitosha View Hotel", "Sofia", "45 Cherni Vrah Blvd", 4,
                "A quiet hotel at the foot of Vitosha mountain with a view over the city.",
                new[] { "Free Wi-Fi", "Parking", "Breakfast" },
                new[] { "Single", "Double", "Twin" },
                4, "Nice view of the mountain and a good breakfast. A bit far from the center.");

            await AddHotelIfMissingAsync(context, demoUser,
                "Old Town Plovdiv Inn", "Plovdiv", "3 Saborna Street", 4,
                "A small family hotel in the Old Town, close to the Roman theatre.",
                new[] { "Free Wi-Fi", "Breakfast" },
                new[] { "Double", "Family Room" },
                5, "Charming place in the Old Town. Perfect for walking around.");

            await AddHotelIfMissingAsync(context, demoUser,
                "Sea Garden Hotel", "Varna", "8 Primorski Blvd", 4,
                "A seaside hotel next to the Sea Garden park and the beach.",
                new[] { "Free Wi-Fi", "Swimming Pool", "Restaurant", "Parking" },
                new[] { "Double", "Twin", "Family Room" },
                null, null);

            await AddHotelIfMissingAsync(context, demoUser,
                "Burgas Bay Hotel", "Burgas", "21 Aleksandrovska Street", 3,
                "A comfortable city hotel, ten minutes on foot from the beach.",
                new[] { "Free Wi-Fi", "Breakfast" },
                new[] { "Single", "Double" },
                3, "Good value for the price, but the rooms are a little small.");

            await AddHotelIfMissingAsync(context, demoUser,
                "Pirin Mountain Lodge", "Bansko", "5 Pirin Street", 4,
                "A mountain lodge close to the ski lift, with a spa for after skiing.",
                new[] { "Free Wi-Fi", "Spa", "Swimming Pool", "Restaurant", "Parking" },
                new[] { "Double", "Family Room", "Suite" },
                5, "Amazing spa and very close to the ski lift. We will come back.");

            await AddHotelIfMissingAsync(context, demoUser,
                "Tsarevets Hill Hotel", "Veliko Tarnovo", "14 Gurko Street", 3,
                "A cosy hotel with a view of the Tsarevets fortress.",
                new[] { "Free Wi-Fi", "Breakfast", "Parking" },
                new[] { "Single", "Double", "Twin" },
                null, null);
        }

        // user@hotel.local / User123! with the User role
        private static async Task<ApplicationUser?> SeedDemoUserAsync(UserManager<ApplicationUser> userManager)
        {
            string email = "user@hotel.local";
            ApplicationUser? user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser();
                user.UserName = email;
                user.Email = email;
                user.FirstName = "Maria";
                user.LastName = "Petrova";
                user.EmailConfirmed = true;

                IdentityResult result = await userManager.CreateAsync(user, "User123!");
                if (result.Succeeded == false)
                {
                    return null;
                }
            }

            bool isUser = await userManager.IsInRoleAsync(user, "User");
            if (isUser == false)
            {
                await userManager.AddToRoleAsync(user, "User");
            }

            return user;
        }

        private static async Task AddAmenityIfMissingAsync(ApplicationDbContext context, string name)
        {
            bool exists = await context.Amenities.AnyAsync(a => a.Name == name);
            if (exists == false)
            {
                Amenity amenity = new Amenity();
                amenity.Name = name;
                context.Amenities.Add(amenity);
                await context.SaveChangesAsync();
            }
        }

        private static async Task AddRoomTypeIfMissingAsync(ApplicationDbContext context, string name, int capacity, decimal price)
        {
            bool exists = await context.RoomTypes.AnyAsync(t => t.Name == name);
            if (exists == false)
            {
                RoomType roomType = new RoomType();
                roomType.Name = name;
                roomType.Capacity = capacity;
                roomType.BasePricePerNight = price;
                context.RoomTypes.Add(roomType);
                await context.SaveChangesAsync();
            }
        }

        // Adds the hotel with its amenities, 3 rooms of each room type (one floor per type)
        // and, if a rating is given, one review from the demo user
        private static async Task AddHotelIfMissingAsync(ApplicationDbContext context, ApplicationUser? reviewer,
            string name, string city, string address, int stars, string description,
            string[] amenityNames, string[] roomTypeNames, int? rating, string? comment)
        {
            bool exists = await context.Hotels.AnyAsync(h => h.Name == name);
            if (exists)
            {
                return;
            }

            Hotel hotel = new Hotel();
            hotel.Name = name;
            hotel.City = city;
            hotel.Address = address;
            hotel.Stars = stars;
            hotel.Description = description;

            foreach (string amenityName in amenityNames)
            {
                Amenity? amenity = await context.Amenities.FirstOrDefaultAsync(a => a.Name == amenityName);
                if (amenity != null)
                {
                    hotel.Amenities.Add(amenity);
                }
            }

            int floor = 1;
            foreach (string roomTypeName in roomTypeNames)
            {
                RoomType? roomType = await context.RoomTypes.FirstOrDefaultAsync(t => t.Name == roomTypeName);
                if (roomType == null)
                {
                    continue;
                }

                for (int i = 1; i <= 3; i++)
                {
                    Room room = new Room();
                    room.RoomNumber = (floor * 100 + i).ToString();
                    room.Floor = floor;
                    room.RoomType = roomType;
                    room.IsAvailable = true;
                    hotel.Rooms.Add(room);
                }

                floor++;
            }

            if (reviewer != null && rating != null && comment != null)
            {
                Review review = new Review();
                review.Rating = rating.Value;
                review.Comment = comment;
                review.UserId = reviewer.Id;
                review.CreatedOn = DateTime.UtcNow.AddDays(-10);
                hotel.Reviews.Add(review);
            }

            context.Hotels.Add(hotel);
            await context.SaveChangesAsync();
        }
    }
}
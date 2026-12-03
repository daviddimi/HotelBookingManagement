using HotelBookingManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options) { }

        // използвам Set<Hotel>() вместо { get; set; } за да не пиша = null! свойството е само за четене и никога не е null, но и двата варианта работят еднакво.
        public DbSet<Hotel> Hotels => Set<Hotel>();
        public DbSet<Amenity> Amenities => Set<Amenity>();
        public DbSet<RoomType> RoomTypes => Set<RoomType>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<PredictionHistory> PredictionHistories => Set<PredictionHistory>();
        public DbSet<HistoricalBooking> HistoricalBookings => Set<HistoricalBooking>();

        //всичко което е в тоя метод се нарича Fluent API.
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Booking>()
                   //един Booking има една Room, а една Room може да има много Bookings. (one-to-many relationship).
                   .HasOne(b => b.Room)
                   .WithMany(r => r.Bookings)
                   .HasForeignKey(b => b.RoomId)
                   //тук използвам DeleteBehavior.Restrict за да не се изтриват Bookings когато се изтрива Room, защото искам да пазя историята на направените резервации, както и да не се изтриват стаи които имат направени резервации. Ако искам да изтрия Room, трябва първо да изтрия всички Bookings за него.
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Booking>()
                   //един Booking има един Payment, а един Payment има един Booking. (one-to-one relationship).
                   .HasOne(b => b.Payment)
                   .WithOne(p => p.Booking)
                   .HasForeignKey<Payment>(p => p.BookingId);
        }

    }
}

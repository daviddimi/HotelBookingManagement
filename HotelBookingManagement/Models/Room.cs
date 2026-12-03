using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Display(Name = "Room number")]
        [Required, StringLength(10)]
        public string RoomNumber { get; set; } = string.Empty;
        public int Floor { get; set; }
        public bool IsAvailable { get; set; } = true;

        public int HotelId { get; set; }
        public Hotel? Hotel { get; set; } 

        public int RoomTypeId { get; set; }
        public RoomType? RoomType { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.Models
{
    public class RoomType
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 10)]
        public int Capacity { get; set; }
        [Display(Name = "Price per night")]

        [Precision(18, 2), Range(1, 100000)]
        public decimal BasePricePerNight { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}

using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.Models
{
    public class Amenity
    {
        public int Id { get; set; }

        //това се казва Data Annotations и се използва за валидация на данните. [Required] означава че полето е задължително, а [StringLength(60)] означава че стрингът не може да бъде по-дълг от 60 символа.
        [Required, StringLength(60)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Hotel> Hotels { get; set; } = new List<Hotel>();
    }
}

using Domain.Models.Base_Entities;

namespace Domain.Models
{
    public sealed class TourModel : BaseEntity
    {
        public string Name { get; set; }
        public string Destination { get; set; }
        public DateTime StartDate { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }

        public ICollection<BookingModel> Bookings { get; set; } = new List<BookingModel>();
    }
}

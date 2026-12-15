using Domain.Enums;
using Domain.Models.Base_Entities;

namespace Domain.Models
{
    public sealed class BookingModel : BaseEntity
    {
        public int TourId { get; set; }
        public TourModel Tour { get; set; }
        public string CustomerName { get; set; }
        public int SeatCount { get; set; }
        public Status Status { get; set; } = Status.Active;
        public decimal TotalPrice { get; set; }
    }
}

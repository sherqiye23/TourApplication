using Domain.Enums;
using Domain.Models;
using Service.Helpers.Enums;

namespace Service.Services.IServices
{
    public interface IBookingService
    {
        void Create(BookingModel booking);
        void Update(int bookingId, BookingModel booking);
        void Delete(int bookingId);
        BookingModel GetById(int bookingId);
        List<BookingModel> GetAll();
        List<BookingModel> GetBookingsByTour(int tourId);
        List<BookingModel> SearchBookings(string customerName);
        void CancelBooking(int bookingId);
        List<BookingModel> FilterBookings(
            Status? status,
            DateTime? fromDate,
            DateTime? toDate,
            SortType sortType);
    }
}

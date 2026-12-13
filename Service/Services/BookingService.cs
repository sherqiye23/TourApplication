using Domain.Enums;
using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Services.IServices;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Service.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        public BookingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void CancelBooking(int bookingId)
        {
            if (bookingId <= 0) throw new Exception(BookingErrorMessages.InvalidBookingId);

            var booking = _unitOfWork.BookingRepository.GetById(bookingId);
            if (booking is null) throw new Exception(BookingErrorMessages.BookingNotFound);
            if (booking.Status == Status.Cancelled) return;

            booking.Status = Status.Cancelled;
            // booking.SeatCount = 0;

            _unitOfWork.BookingRepository.Update(booking);
            _unitOfWork.SaveChanges();
        }

        public void Create(BookingModel booking)
        {
            if (booking is null) throw new Exception(BookingErrorMessages.BookingNotFound);
            if (booking.TourId <= 0) throw new Exception(TourErrorMessages.InvalidTourId);
            var tour = _unitOfWork.TourRepository.GetById(booking.TourId, "Bookings");
            if (tour is null) throw new Exception(TourErrorMessages.TourNotFound);
            booking.CustomerName = booking.CustomerName.Trim();
            if (string.IsNullOrWhiteSpace(booking.CustomerName)) throw new Exception(BookingErrorMessages.InvalidBookingCustomerNameException);
            var user = _unitOfWork.RegisterRepository.Find(x => x.FullName.ToLower() == booking.CustomerName.ToLower()).FirstOrDefault();
            if (user is null) throw new Exception(RegisterErrorMessages.UserNotFound);
            if (booking.SeatCount <= 0) throw new Exception(BookingErrorMessages.InvalidSeatCount);

            int count = 0;
            foreach (var book in tour.Bookings)
            {
                if (book.Status == Status.Active) count += book.SeatCount;
            }
            int availableSeats = tour.Capacity - count;
            if (booking.SeatCount > availableSeats) throw new Exception(BookingErrorMessages.NotEnoughSeats(availableSeats));

            _unitOfWork.BookingRepository.Create(booking);
            _unitOfWork.SaveChanges();
        }

        public void Delete(int bookingId)
        {
            if (bookingId <= 0) throw new Exception(BookingErrorMessages.InvalidBookingId);
            var deletedBooking = _unitOfWork.BookingRepository.GetById(bookingId);
            if (deletedBooking is null) throw new Exception(BookingErrorMessages.BookingNotFound);

            _unitOfWork.BookingRepository.Delete(deletedBooking);
            _unitOfWork.SaveChanges();
        }

        public List<BookingModel> FilterBookings(
            Status? status, 
            DateTime? fromDate, 
            DateTime? toDate,
            SortType sortType)
        {
            var finded = _unitOfWork.BookingRepository.Find(x =>
            (status == null || x.Status == status) &&
            (fromDate == null || x.CreatedDate >= fromDate) &&
            (toDate == null || x.CreatedDate <= toDate));

            if (sortType == SortType.ASC) finded = finded.OrderBy(p => p.SeatCount).ToList();
            else finded = finded.OrderByDescending(p => p.SeatCount).ToList();

            if (finded.Count == 0) throw new Exception(BookingErrorMessages.EmptyBookingTable);
            return finded;
        }

        public List<BookingModel> GetAll()
        {
            var bookings = _unitOfWork.BookingRepository.GetAll();
            if (bookings.Count == 0) throw new Exception(BookingErrorMessages.EmptyBookingTable);
            return bookings;
        }

        public List<BookingModel> GetBookingsByTour(int tourId)
        {
            if (tourId <= 0) throw new Exception(TourErrorMessages.InvalidTourId);
            var tour = _unitOfWork.TourRepository.GetById(tourId, "Bookings");
            if (tour is null) throw new Exception(TourErrorMessages.TourNotFound);
            if (tour.Bookings.Count == 0) throw new Exception(BookingErrorMessages.EmptyBookingTable);
            return tour.Bookings.ToList();
        }

        public BookingModel GetById(int bookingId)
        {
            if (bookingId <= 0) throw new Exception(BookingErrorMessages.InvalidBookingId);
            var booking = _unitOfWork.BookingRepository.GetById(bookingId);
            if (booking is null) throw new Exception(BookingErrorMessages.BookingNotFound);

            return booking;
        }

        public List<BookingModel> SearchBookings(string customerName)
        {
            var finded = _unitOfWork.BookingRepository.Find(x => x.CustomerName.Contains(customerName));
            if (finded.Count == 0) throw new Exception(BookingErrorMessages.EmptyBookingTable);
            return finded;
        }

        public void Update(int bookingId, BookingModel booking)
        {
            if (bookingId <= 0)throw new Exception(BookingErrorMessages.InvalidBookingId);

            var existingBooking = _unitOfWork.BookingRepository.GetById(bookingId);

            if (existingBooking is null || booking is null) throw new Exception(BookingErrorMessages.BookingNotFound);

            // muellim dese tourid deyismek olur, onda bunu yazacagiq
            //if (booking.TourId <= 0) throw new Exception(TourErrorMessages.InvalidTourId);
            // var tour = _unitOfWork.TourRepository.GetById(booking.TourId, "Bookings");

            var tour = _unitOfWork.TourRepository.GetById(existingBooking.TourId, "Bookings"); // bunu sileceyik
            if (tour is null) throw new Exception(TourErrorMessages.TourNotFound);

            if (string.IsNullOrWhiteSpace(booking.CustomerName)) throw new Exception(BookingErrorMessages.InvalidBookingCustomerNameException);

            booking.CustomerName = booking.CustomerName.Trim();
            var user = _unitOfWork.RegisterRepository
                .Find(x => x.FullName.ToLower() == booking.CustomerName.ToLower()).FirstOrDefault();
            if (user is null) throw new Exception(RegisterErrorMessages.UserNotFound);
            if (booking.SeatCount <= 0) throw new Exception(BookingErrorMessages.InvalidSeatCount);

            int count = 0;
            foreach (var book in tour.Bookings)
            {
                if (book.Status == Status.Active && book.Id != bookingId) count += book.SeatCount;
            }

            int availableSeats = tour.Capacity - count;
            if (existingBooking.Status == Status.Active && booking.SeatCount > availableSeats)
                throw new Exception(BookingErrorMessages.NotEnoughSeats(availableSeats));

            //existingBooking.TourId = booking.TourId;
            existingBooking.CustomerName = booking.CustomerName;
            existingBooking.SeatCount = booking.SeatCount;

            _unitOfWork.BookingRepository.Update(existingBooking);
            _unitOfWork.SaveChanges();
        }
    }
}

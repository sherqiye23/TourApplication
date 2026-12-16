using Domain.Models;
using Service.Helpers.Constants.Error;
using Service.Helpers.Constants.Success;
using Service.Helpers.Constants.Warning;
using Service.Services.IServices;
using ShopApplication.UI;

namespace TourApplication.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;
        public BookingController(IBookingService bookingService, ITourService tourService)
        {
            _bookingService = bookingService;
            _tourService = tourService;
        }

        public void GetAllBooking()
        {
            ConsoleUi.RunOperation(() =>
            {
                var bookings = _bookingService.GetAll();

                if (bookings.Count == 0)
                {
                    ConsoleUi.Info(BookingErrorMessages.EmptyBookingTable);
                    return;
                }
                ConsoleUi.BookingTable(bookings);
            });
        }
        public void GetByIdBooking()
        {
            bool hasBookings = false;
            ConsoleUi.RunOperation(() =>
            {
                var bookings = _bookingService.GetAll();

                if (bookings.Count == 0)
                {
                    ConsoleUi.Info(BookingErrorMessages.EmptyBookingTable);
                    return;
                }

                ConsoleUi.BookingTable(bookings);
                hasBookings = true;
            });
            if (!hasBookings) return;

            while (true)
            {
                ConsoleUi.Prompt($"Enter booking id ({ConsoleUi.BackHint}): ");
                string? input = ConsoleUi.ReadInput();

                if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (!int.TryParse(input, out int id) || id <= 0)
                {
                    ConsoleUi.Error(BookingWarningMessages.CorrectId);
                    continue;
                }

                bool found = false;

                ConsoleUi.RunOperation(() =>
                {
                    var booking = _bookingService.GetById(id);
                    ConsoleUi.BookingTable([booking]);
                    found = true;
                });

                if (found) return;
            }
        }
        public void DeleteBooking()
        {
            bool hasBookings = false;
            ConsoleUi.RunOperation(() =>
            {
                var bookings = _bookingService.GetAll();

                if (bookings.Count == 0)
                {
                    ConsoleUi.Info(BookingErrorMessages.EmptyBookingTable);
                    return;
                }

                ConsoleUi.BookingTable(bookings);
                hasBookings = true;
            });
            if (!hasBookings) return;

            while (true)
            {
                ConsoleUi.Prompt($"Enter booking id ({ConsoleUi.BackHint}): ");
                string? input = ConsoleUi.ReadInput();

                if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (!int.TryParse(input, out int id) || id <= 0)
                {
                    ConsoleUi.Error(BookingWarningMessages.CorrectId);
                    continue;
                }

                bool deleted = false;
                ConsoleUi.RunOperation(() =>
                {
                    _bookingService.Delete(id);
                    deleted = true;
                });

                if (deleted)
                {
                    ConsoleUi.Success(BookingSuccessMessages.BookingDeletedSucces);
                    return;
                }
            }
        }
        
    }
}

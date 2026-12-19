using Domain.Enums;
using Domain.Models;
using Service.Helpers.Constants.Error;
using Service.Helpers.Constants.Success;
using Service.Helpers.Constants.Warning;
using Service.Helpers.Enums;
using Service.Services.IServices;
using System.Globalization;
using TourApplication.UI;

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
        public void CreateBooking(string customerName)
        {
            bool hasTours = false;
            ConsoleUi.RunOperation(() =>
            {
                var tours = _tourService.GetAll();

                if (tours.Count == 0)
                {
                    ConsoleUi.Info(TourErrorMessages.EmptyTourTable);
                    return;
                }

                ConsoleUi.TourTable(tours);
                hasTours = true;
            });
            if (!hasTours) return;

            while (true)
            {
                int seatCount;
                int id;
                int availableSeats;
                TourModel? existingTour = null;
                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour id ({ConsoleUi.BackHint}): ");
                    string? input = ConsoleUi.ReadInput();

                    if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (!int.TryParse(input, out id) || id <= 0)
                    {
                        ConsoleUi.Error(TourWarningMessages.CorrectId);
                        continue;
                    }

                    ConsoleUi.RunOperation(() =>
                    {
                        existingTour = _tourService.GetById(id);
                    });

                    if (existingTour is null) continue;
                    if (existingTour.StartDate <= DateTime.Now)
                    {
                        ConsoleUi.Error(BookingErrorMessages.TourAlreadyStarted);
                        continue;
                    }
                    availableSeats = existingTour.Capacity - existingTour.Bookings
                        .Where(x => x.Status == Status.Active)
                        .Sum(x => x.SeatCount);
                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter seat count ({ConsoleUi.BackHint}): ");
                    string? inputSeatCount = ConsoleUi.ReadInput();

                    if (inputSeatCount is null || string.Equals(inputSeatCount, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (!int.TryParse(inputSeatCount, out seatCount) || seatCount <= 0)
                    {
                        ConsoleUi.Error(BookingErrorMessages.InvalidSeatCount);
                        continue;
                    }
                    if (seatCount > availableSeats)
                    {
                        ConsoleUi.Error(BookingErrorMessages.NotEnoughSeats(availableSeats));
                        continue;
                    }
                    break;
                }

                bool created = false;
                ConsoleUi.RunOperation(() =>
                {
                    _bookingService.Create(new BookingModel
                    {
                        CustomerName = customerName,
                        TourId = id,
                        SeatCount = seatCount,
                    });

                    created = true;
                });

                if (created)
                {
                    ConsoleUi.Success(BookingSuccessMessages.BookingCreatedSucces);
                    return;
                }
            }
        }
        public void UpdateBooking()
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
                int id;
                int seatCount;
                BookingModel? existingBooking = null;
                while (true)
                {
                    ConsoleUi.Prompt($"Enter booking id ({ConsoleUi.BackHint}): ");
                    string? input = ConsoleUi.ReadInput();

                    if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (!int.TryParse(input, out id) || id <= 0)
                    {
                        ConsoleUi.Error(BookingWarningMessages.CorrectId);
                        continue;
                    }
                    ConsoleUi.RunOperation(() =>
                    {
                        existingBooking = _bookingService.GetById(id);
                    });
                    if (existingBooking is null) continue;
                    if (existingBooking.Status == Status.Cancelled)
                    {
                        ConsoleUi.Error(BookingErrorMessages.CancelledBookingUpdate);
                        continue;
                    }
                    TourModel? bookingTour = null;

                    ConsoleUi.RunOperation(() =>
                    {
                        bookingTour = _tourService.GetById(existingBooking.TourId);
                    });

                    if (bookingTour is null) continue;

                    if (bookingTour.StartDate <= DateTime.Now)
                    {
                        ConsoleUi.Error(BookingErrorMessages.TourAlreadyStarted);
                        continue;
                    }
                    break;
                }
                while (true)
                {
                    ConsoleUi.Prompt($"Enter seat count ({existingBooking.SeatCount}) ({ConsoleUi.BackHint}): ");
                    string? inputSeatCount = ConsoleUi.ReadInput();

                    if (inputSeatCount is null || string.Equals(inputSeatCount, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (string.IsNullOrWhiteSpace(inputSeatCount))
                    {
                        seatCount = existingBooking.SeatCount;
                    }
                    else if (!int.TryParse(inputSeatCount, out seatCount) || seatCount <= 0)
                    {
                        ConsoleUi.Error(BookingErrorMessages.InvalidSeatCount);
                        continue;
                    }
                    if (seatCount < existingBooking.SeatCount)
                    {
                        ConsoleUi.Error(BookingErrorMessages.SeatCountReductionNotAllowed);
                        continue;
                    }
                    bool valid = false;

                    ConsoleUi.RunOperation(() =>
                    {
                        var tour = _tourService.GetById(existingBooking.TourId);
                        var bookings = _bookingService.GetBookingsByTour(tour.Id);

                        int bookedSeats = bookings
                            .Where(x => x.Status == Status.Active && x.Id != id)
                            .Sum(x => x.SeatCount);

                        int availableSeats = tour.Capacity - bookedSeats;

                        if (seatCount > availableSeats)
                        {
                            ConsoleUi.Error(BookingErrorMessages.NotEnoughSeats(availableSeats));
                            return;
                        }

                        valid = true;
                    });

                    if (!valid) continue;
                    break;
                }
                if (seatCount > existingBooking.SeatCount)
                {
                    TourModel? tour = null;

                    ConsoleUi.RunOperation(() =>
                    {
                        tour = _tourService.GetById(existingBooking.TourId);
                    });

                    if (tour is null) continue;

                    int difference = seatCount - existingBooking.SeatCount;
                    while (true)
                    {
                        ConsoleUi.Prompt($"Each of the {difference} additional seats will cost {tour.Price:F2} AZN. Do you agree? (yes/no) ({ConsoleUi.BackHint}): ");
                        string? confirmation = ConsoleUi.ReadInput();

                        if (confirmation is null ||
                            string.Equals(confirmation, "exit", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(confirmation, "no", StringComparison.OrdinalIgnoreCase))
                        {
                            return;
                        }

                        if (string.Equals(confirmation, "yes", StringComparison.OrdinalIgnoreCase))
                            break;

                        ConsoleUi.Error("Please enter yes or no.");
                    }
                }

                bool updated = false;
                ConsoleUi.RunOperation(() =>
                {
                    _bookingService.Update(id, new BookingModel
                    {
                        SeatCount = seatCount
                    });
                    updated = true;
                });

                if (updated)
                {
                    ConsoleUi.Success(BookingSuccessMessages.BookingUpdatedSucces);
                    return;
                }
            }
        }
        public void GetBookingsByTour()
        {
            bool hasTours = false;
            ConsoleUi.RunOperation(() =>
            {
                var tours = _tourService.GetAll();

                if (tours.Count == 0)
                {
                    ConsoleUi.Info(TourErrorMessages.EmptyTourTable);
                    return;
                }

                ConsoleUi.TourTable(tours);
                hasTours = true;
            });
            if (!hasTours) return;

            while (true)
            {
                ConsoleUi.Prompt($"Enter tour id ({ConsoleUi.BackHint}): ");
                string? input = ConsoleUi.ReadInput();

                if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (!int.TryParse(input, out int id) || id <= 0)
                {
                    ConsoleUi.Error(TourWarningMessages.CorrectId);
                    continue;
                }
                ConsoleUi.RunOperation(() =>
                {
                    var bookings = _bookingService.GetBookingsByTour(id);
                    if (bookings.Count == 0)
                    {
                        ConsoleUi.Info(BookingErrorMessages.EmptyBookingTable);
                        return;
                    }
                    ConsoleUi.BookingTable(bookings);
                });
            }
        }
        public void SearchBookings()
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
                hasBookings = true;
            });
            if (!hasBookings) return;
            while (true)
            {
                ConsoleUi.Prompt($"Enter keyword ({ConsoleUi.BackHint}): ");
                string? keyword = ConsoleUi.ReadInput();

                if (keyword is null || string.Equals(keyword, "exit", StringComparison.OrdinalIgnoreCase))
                    return;
                if (keyword.Length > 100)
                {
                    ConsoleUi.Error(BookingErrorMessages.KeywordTooLong);
                    continue;
                }
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    ConsoleUi.RunOperation(() =>
                    {
                        var bookings = _bookingService.GetAll();
                        ConsoleUi.BookingTable(bookings);
                    });
                    continue;
                }
                ConsoleUi.RunOperation(() =>
                {
                    var bookings = _bookingService.SearchBookings(keyword);
                    if (bookings.Count == 0)
                    {
                        ConsoleUi.Info(BookingWarningMessages.FoundBooking);
                        return;
                    }
                    ConsoleUi.BookingTable(bookings);
                });
            }
        }
        public void CancelBooking()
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

                bool cancelled = false;
                ConsoleUi.RunOperation(() =>
                {
                    _bookingService.CancelBooking(id);
                    cancelled = true;
                });

                if (cancelled)
                {
                    ConsoleUi.Success(BookingSuccessMessages.BookingCancelledSucces);
                    return;
                }
            }
        }
        public void FilterBookings()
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
                hasBookings = true;
            });
            if (!hasBookings) return;
            while (true)
            {
                Status? status = null;
                DateTime? fromDate = null;
                DateTime? toDate = null;
                SortType sortType;
                while (true)
                {
                    ConsoleUi.Prompt($"Enter booking status (1 - Active, 2 - Cancelled) ({ConsoleUi.BackHint}): ");
                    string? inputStatus = ConsoleUi.ReadInput();

                    if (inputStatus is null || string.Equals(inputStatus, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (!string.IsNullOrWhiteSpace(inputStatus))
                    {
                        if (!int.TryParse(inputStatus, out int bookStatus)
                            || (bookStatus != 1 && bookStatus != 2))
                        {
                            ConsoleUi.Error(BookingErrorMessages.InvalidStatusType);
                            continue;
                        }

                        status = (Status)bookStatus;
                    }
                    break;
                }
                while (true)
                {
                    ConsoleUi.Prompt($"Enter from date (dd.mm.yyyy) ({ConsoleUi.BackHint}): ");
                    string? inputFromDate = ConsoleUi.ReadInput();

                    if (inputFromDate is null || string.Equals(inputFromDate, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (!string.IsNullOrWhiteSpace(inputFromDate))
                    {
                        if (!DateTime.TryParseExact(inputFromDate, "dd.MM.yyyy",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                        {
                            ConsoleUi.Error(BookingErrorMessages.InvalidBookingCreatedDateFormat);
                            continue;
                        }
                        fromDate = parsedDate;
                    }
                    break;
                }
                while (true)
                {
                    ConsoleUi.Prompt($"Enter to date (dd.mm.yyyy) ({ConsoleUi.BackHint}): ");
                    string? inputToDate = ConsoleUi.ReadInput();

                    if (inputToDate is null || string.Equals(inputToDate, "exit", StringComparison.OrdinalIgnoreCase))
                        return;
                    if (string.IsNullOrWhiteSpace(inputToDate))
                    {
                        toDate = null;
                        break;
                    }
                    if (!DateTime.TryParseExact(inputToDate, "dd.MM.yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                    {
                        ConsoleUi.Error(BookingErrorMessages.InvalidBookingCreatedDateFormat);
                        continue;
                    }
                    toDate = parsedDate;

                    if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
                    {
                        ConsoleUi.Error(BookingErrorMessages.InvalidFromAndToDate);
                        continue;
                    }
                    break;
                }
                while (true)
                {
                    ConsoleUi.Prompt($"Enter sort type (1 - ASC, 2 - DESC) ({ConsoleUi.BackHint}): ");
                    string? inputSort = ConsoleUi.ReadInput();

                    if (inputSort is null || string.Equals(inputSort, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (!int.TryParse(inputSort, out int sort) || (sort != 1 && sort != 2))
                    {
                        ConsoleUi.Error("Invalid sort type.");
                        continue;
                    }

                    sortType = (SortType)sort;
                    break;
                }

                ConsoleUi.RunOperation(() =>
                {
                    var bookings = _bookingService.FilterBookings(
                        status,
                        fromDate,
                        toDate,
                        sortType
                    );

                    if (bookings.Count == 0)
                    {
                        ConsoleUi.Info(BookingWarningMessages.FoundBooking);
                        return;
                    }
                    ConsoleUi.BookingTable(bookings);
                });
            }
        }
    }
}

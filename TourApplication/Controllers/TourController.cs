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
    public class TourController
    {
        private readonly ITourService _tourService;
        public TourController(ITourService tourService)
        {
            _tourService = tourService;
        }

        public void GetAllTour()
        {
            ConsoleUi.RunOperation(() =>
            {
                var tours = _tourService.GetAll();

                if (tours.Count == 0)
                {
                    ConsoleUi.Info(TourErrorMessages.EmptyTourTable);
                    return;
                }
                ConsoleUi.TourTable(tours);
            });
        }
        public void GetByIdTour()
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

                if (input is null ||
                    string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                if (!int.TryParse(input, out int id) || id <= 0)
                {
                    ConsoleUi.Error(TourWarningMessages.CorrectId);
                    continue;
                }

                bool found = false;

                ConsoleUi.RunOperation(() =>
                {
                    var tour = _tourService.GetById(id);
                    ConsoleUi.TourTable([tour]);
                    found = true;
                });

                if (found)
                {
                    return;
                }
            }
        }
        public void CreateTour()
        {
            while (true)
            {
                string? tourName;
                string? tourDestination;
                string? tourDate;
                string? inputPrice;
                string? inputCapacity;

                DateTime startDate;
                decimal tourPrice;
                int tourCapacity;

                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour name ({ConsoleUi.BackHint}): ");
                    tourName = ConsoleUi.ReadInput();

                    if (tourName is null || string.Equals(tourName, "exit", StringComparison.OrdinalIgnoreCase)) return;
                    if (string.IsNullOrWhiteSpace(tourName) || tourName.Length > 50)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourNameException);
                        continue;
                    }
                    break;
                }
                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour destination ({ConsoleUi.BackHint}): ");
                    tourDestination = ConsoleUi.ReadInput();

                    if (tourDestination is null || string.Equals(tourDestination, "exit", StringComparison.OrdinalIgnoreCase)) return;
                    if (string.IsNullOrWhiteSpace(tourDestination) || tourDestination.Length > 20)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourDestinationException);
                        continue;
                    }
                    break;
                }
                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour start date (dd.mm.yyyy) ({ConsoleUi.BackHint}): ");
                    tourDate = ConsoleUi.ReadInput();

                    if (tourDate is null || string.Equals(tourDate, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (!DateTime.TryParseExact(tourDate, "dd.MM.yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourStartDateFormat);
                        continue;
                    }
                    if (startDate <= DateTime.Now)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourStartDateException);
                        continue;
                    }
                    break;
                }
                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour price ({ConsoleUi.BackHint}): ");
                    inputPrice = ConsoleUi.ReadInput();

                    if (inputPrice is null || string.Equals(inputPrice, "exit", StringComparison.OrdinalIgnoreCase))
                        return;
                    if (!TryParsePrice(inputPrice, out tourPrice) || tourPrice <= 0)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourPrice);
                        continue;
                    }
                    break;
                }
                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour capacity ({ConsoleUi.BackHint}): ");
                    inputCapacity = ConsoleUi.ReadInput();

                    if (inputCapacity is null || string.Equals(inputCapacity, "exit", StringComparison.OrdinalIgnoreCase)) return;
                    if (!int.TryParse(inputCapacity, out tourCapacity) || tourCapacity <= 0 || tourCapacity > 1000)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourCapacity);
                        continue;
                    }
                    break;
                }
                bool created = false;
                ConsoleUi.RunOperation(() =>
                {
                    _tourService.Create(new TourModel
                    {
                        Name = tourName,
                        Destination = tourDestination,
                        Price = tourPrice,
                        Capacity = tourCapacity,
                        StartDate = startDate
                    });

                    created = true;
                });

                if (created)
                {
                    ConsoleUi.Success(TourSuccessMessages.TourCreatedSucces);
                    return;
                }
            }
        }
        public void DeleteTour()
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
                string? input;
                int id;
                ConsoleUi.Prompt($"Enter tour id ({ConsoleUi.BackHint}): ");
                input = ConsoleUi.ReadInput();

                if (input is null ||
                    string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                if (!int.TryParse(input, out id) || id <= 0)
                {
                    ConsoleUi.Error(TourWarningMessages.CorrectId);
                    continue;
                }

                TourModel? tour = null;

                ConsoleUi.RunOperation(() =>
                {
                    tour = _tourService.GetById(id);
                });

                if (tour is null) continue;

                if (tour.Bookings.Count > 0)
                {
                    while (true)
                    {
                        ConsoleUi.Prompt($"This tour has {tour.Bookings.Count} bookings. Delete the tour and all its bookings? (yes/no): ");
                        string? confirmation = ConsoleUi.ReadInput();

                        if (confirmation is null ||
                            string.Equals(confirmation, "exit", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(confirmation, "no", StringComparison.OrdinalIgnoreCase))
                            return;

                        if (string.Equals(confirmation, "yes", StringComparison.OrdinalIgnoreCase))
                            break;

                        ConsoleUi.Error("Please enter yes or no.");
                    }
                }

                bool deleted = false;
                ConsoleUi.RunOperation(() =>
                {
                    _tourService.Delete(id);
                    deleted = true;
                });

                if (deleted)
                {
                    ConsoleUi.Success(TourSuccessMessages.TourDeletedSucces);
                    return;
                }
            }
        }
        public void UpdateTour()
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

                TourModel? existingTour = null;

                ConsoleUi.RunOperation(() =>
                {
                    existingTour = _tourService.GetById(id);
                });

                if (existingTour is null) continue;

                string? tourName;
                string? tourDestination;
                DateTime startDate;
                decimal tourPrice;
                int tourCapacity;

                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour name ({existingTour.Name}) ({ConsoleUi.BackHint}): ");
                    tourName = ConsoleUi.ReadInput();

                    if (tourName is null || string.Equals(tourName, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(tourName))
                    {
                        tourName = existingTour.Name;
                    }

                    if (tourName.Length > 50)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourNameException);
                        continue;
                    }

                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour destination ({existingTour.Destination}) ({ConsoleUi.BackHint}): ");
                    tourDestination = ConsoleUi.ReadInput();

                    if (tourDestination is null || string.Equals(tourDestination, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(tourDestination))
                    {
                        tourDestination = existingTour.Destination;
                    }

                    if (tourDestination.Length > 20)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourDestinationException);
                        continue;
                    }

                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour start date ({existingTour.StartDate:dd.MM.yyyy}) ({ConsoleUi.BackHint}): ");
                    string? tourDate = ConsoleUi.ReadInput();

                    if (tourDate is null || string.Equals(tourDate, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(tourDate))
                    {
                        startDate = existingTour.StartDate;
                        break;
                    }

                    if (!DateTime.TryParseExact(tourDate, "dd.MM.yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourStartDateFormat);
                        continue;
                    }

                    if (startDate != existingTour.StartDate && startDate <= DateTime.Now)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourStartDateException);
                        continue;
                    }

                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour price ({existingTour.Price}) ({ConsoleUi.BackHint}): ");
                    string? inputPrice = ConsoleUi.ReadInput();

                    if (inputPrice is null || string.Equals(inputPrice, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(inputPrice))
                    {
                        tourPrice = existingTour.Price;
                        break;
                    }

                    if (!TryParsePrice(inputPrice, out tourPrice) || tourPrice <= 0)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourPrice);
                        continue;
                    }

                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour capacity ({existingTour.Capacity}) ({ConsoleUi.BackHint}): ");
                    string? inputCapacity = ConsoleUi.ReadInput();

                    if (inputCapacity is null || string.Equals(inputCapacity, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(inputCapacity))
                    {
                        tourCapacity = existingTour.Capacity;
                        break;
                    }

                    if (!int.TryParse(inputCapacity, out tourCapacity) || tourCapacity <= 0)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourCapacity);
                        continue;
                    }

                    break;
                }

                bool updated = false;
                ConsoleUi.RunOperation(() =>
                {
                    _tourService.Update(id, new TourModel
                    {
                        Name = tourName,
                        Destination = tourDestination,
                        Price = tourPrice,
                        Capacity = tourCapacity,
                        StartDate = startDate
                    });

                    updated = true;
                });

                if (updated)
                {
                    ConsoleUi.Success(TourSuccessMessages.TourUpdatedSucces);
                    return;
                }
            }
        }
        public void SearchTours()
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
                hasTours = true;
            });
            if (!hasTours) return;
            while (true)
            {
                ConsoleUi.Prompt($"Enter keyword ({ConsoleUi.BackHint}): ");
                string? keyword = ConsoleUi.ReadInput();

                if (keyword is null || string.Equals(keyword, "exit", StringComparison.OrdinalIgnoreCase)) return;
                if (keyword.Length > 50)
                {
                    ConsoleUi.Error(TourErrorMessages.KeywordTooLong);
                    continue;
                }
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    ConsoleUi.RunOperation(() =>
                    {
                        var tours = _tourService.GetAll();
                        ConsoleUi.TourTable(tours);
                    });
                    continue;
                }

                ConsoleUi.RunOperation(() =>
                {
                    var tours = _tourService.SearchTours(keyword);
                    if (tours.Count == 0)
                    {
                        ConsoleUi.Info(TourWarningMessages.FoundTour);
                        return;
                    }
                    ConsoleUi.TourTable(tours);
                });
            }
        }
        public void GetAvailableSeatsTours()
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
                    int availableSeats = _tourService.GetAvailableSeats(id);

                    ConsoleUi.Info($"{TourWarningMessages.AvailableSeats} {availableSeats}");
                });
            }
        }
        public void GetMostBookedTours()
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
                ConsoleUi.Prompt($"Enter top count ({ConsoleUi.BackHint}): ");
                string? input = ConsoleUi.ReadInput();

                if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (!int.TryParse(input, out int topCount) || topCount <= 0)
                {
                    ConsoleUi.Error(TourWarningMessages.CorrectNumber);
                    continue;
                }
                ConsoleUi.RunOperation(() =>
                {
                    var mostTours = _tourService.GetMostBookedTours(topCount);
                    if (mostTours.Count == 0)
                    {
                        ConsoleUi.Info(TourWarningMessages.FoundTour);
                        return;
                    }
                    ConsoleUi.MostBookedToursTable(mostTours);
                });
            }
        }
        public void FilterTours()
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
                string? tourDestination;
                DateTime? fromDate;
                DateTime? toDate;
                decimal? tourMinPrice;
                decimal? tourMaxPrice;
                SortType sortType;

                ConsoleUi.Prompt($"Enter tour destination ({ConsoleUi.BackHint}): ");
                tourDestination = ConsoleUi.ReadInput();

                if (tourDestination is null ||
                    string.Equals(tourDestination, "exit", StringComparison.OrdinalIgnoreCase))
                    return;
                if (tourDestination.Length > 20)
                {
                    ConsoleUi.Error(TourErrorMessages.DestinationTooLong);
                    continue;
                }

                if (string.IsNullOrWhiteSpace(tourDestination))
                {
                    tourDestination = null;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter from date (dd.mm.yyyy) ({ConsoleUi.BackHint}): ");
                    string? inputFromDate = ConsoleUi.ReadInput();

                    if (inputFromDate is null ||
                        string.Equals(inputFromDate, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(inputFromDate))
                    {
                        fromDate = null;
                        break;
                    }

                    if (!DateTime.TryParseExact(inputFromDate, "dd.MM.yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourStartDateFormat);
                        continue;
                    }

                    fromDate = parsedDate;
                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter to date (dd.mm.yyyy) ({ConsoleUi.BackHint}): ");
                    string? inputToDate = ConsoleUi.ReadInput();

                    if (inputToDate is null ||
                        string.Equals(inputToDate, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(inputToDate))
                    {
                        toDate = null;
                        break;
                    }

                    if (!DateTime.TryParseExact(inputToDate, "dd.MM.yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourStartDateFormat);
                        continue;
                    }

                    toDate = parsedDate;

                    if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidFromAndToDate);
                        continue;
                    }

                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter min price ({ConsoleUi.BackHint}): ");
                    string? inputMinPrice = ConsoleUi.ReadInput();

                    if (inputMinPrice is null ||
                        string.Equals(inputMinPrice, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(inputMinPrice))
                    {
                        tourMinPrice = null;
                        break;
                    }

                    if (!TryParsePrice(inputMinPrice, out decimal minPrice))
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourPrice);
                        continue;
                    }

                    tourMinPrice = minPrice;
                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter tour max price ({ConsoleUi.BackHint}): ");
                    string? inputMaxPrice = ConsoleUi.ReadInput();

                    if (inputMaxPrice is null ||
                        string.Equals(inputMaxPrice, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(inputMaxPrice))
                    {
                        tourMaxPrice = null;
                        break;
                    }

                    if (!TryParsePrice(inputMaxPrice, out decimal maxPrice))
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidTourPrice);
                        continue;
                    }

                    tourMaxPrice = maxPrice;

                    if (tourMinPrice.HasValue && tourMaxPrice.HasValue &&
                        tourMinPrice > tourMaxPrice)
                    {
                        ConsoleUi.Error(TourErrorMessages.InvalidMinAndMaxPrice);
                        continue;
                    }

                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter sort type (1 - ASC, 2 - DESC) ({ConsoleUi.BackHint}): ");
                    string? inputSort = ConsoleUi.ReadInput();

                    if (inputSort is null ||
                        string.Equals(inputSort, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (!int.TryParse(inputSort, out int sort) ||
                        (sort != 1 && sort != 2))
                    {
                        ConsoleUi.Error("Invalid sort type.");
                        continue;
                    }

                    sortType = (SortType)sort;
                    break;
                }

                ConsoleUi.RunOperation(() =>
                {
                    var tours = _tourService.FilterTours(
                        tourDestination,
                        tourMinPrice,
                        tourMaxPrice,
                        fromDate,
                        toDate,
                        sortType
                    );

                    if (tours.Count == 0)
                    {
                        ConsoleUi.Info(TourWarningMessages.FoundTour);
                        return;
                    }

                    ConsoleUi.TourTable(tours);
                });
            }
        }

        private static bool TryParsePrice(string input, out decimal price)
        {
            const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            return decimal.TryParse(input.Replace(',', '.'), style,
                CultureInfo.InvariantCulture, out price)
                && price >= 0
                && price <= 10_000m
                && decimal.Round(price, 2) == price;
        }

    }
}

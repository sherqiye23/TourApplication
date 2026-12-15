using Domain.Enums;
using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants.Error;
using Service.Helpers.Enums;
using Service.Services.IServices;

namespace Service.Services
{
    public class TourService : ITourService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TourService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void Create(TourModel tour)
        {
            if (tour is null) throw new Exception(TourErrorMessages.TourNotFound);
            if (tour.Name.Length > 50 || tour.Name.Length == 0) throw new Exception(TourErrorMessages.InvalidTourNameException);
            if (tour.Destination.Length > 20 || tour.Destination.Length == 0)
                throw new Exception(TourErrorMessages.InvalidTourDestinationException);
            if (tour.StartDate <= DateTime.Now) throw new Exception(TourErrorMessages.InvalidTourStartDateException);
            if (tour.Capacity <= 0) throw new Exception(TourErrorMessages.InvalidTourCapacity);
            if (tour.Price <= 0) throw new Exception(TourErrorMessages.InvalidTourPrice);

            _unitOfWork.TourRepository.Create(tour);
            _unitOfWork.SaveChanges();
        }
        public void Delete(int tourId)
        {
            if (tourId <= 0) throw new Exception(TourErrorMessages.InvalidTourId);
            var deletedTour = _unitOfWork.TourRepository.GetById(tourId);
            if (deletedTour is null) throw new Exception(TourErrorMessages.TourNotFound);

            _unitOfWork.TourRepository.Delete(deletedTour);
            _unitOfWork.SaveChanges();
        }

        public List<TourModel> FilterTours(
            string? destination,
            decimal? minPrice,
            decimal? maxPrice,
            DateTime? fromDate,
            DateTime? toDate,
            SortType sortType)
        {
            var finded = _unitOfWork.TourRepository.Find(x =>
            (destination == null || x.Destination == destination) &&
            (minPrice == null || x.Price >= minPrice) &&
            (maxPrice == null || x.Price <= maxPrice) &&
            (fromDate == null || x.StartDate >= fromDate) &&
            (toDate == null || x.StartDate <= toDate));

            if (sortType == SortType.ASC) finded = finded.OrderBy(p => p.Price).ToList();
            else finded = finded.OrderByDescending(p => p.Price).ToList();

            if (finded.Count == 0) throw new Exception(TourErrorMessages.EmptyTourTable);
            return finded;
        }

        public List<TourModel> GetAll()
        {
            var tours = _unitOfWork.TourRepository.GetAll();
            if (tours.Count == 0) throw new Exception(TourErrorMessages.EmptyTourTable);
            return tours;
        }

        public int GetAvailableSeats(int tourId)
        {
            if (tourId <= 0) throw new Exception(TourErrorMessages.InvalidTourId);
            var tour = _unitOfWork.TourRepository.GetById(tourId, "Bookings");
            if (tour is null) throw new Exception(TourErrorMessages.TourNotFound);
            int count = 0;
            foreach (var book in tour.Bookings)
            {
                if (book.Status == Status.Active) count += book.SeatCount;
            }
            return tour.Capacity - count;
        }

        public TourModel GetById(int tourId)
        {
            if (tourId <= 0) throw new Exception(TourErrorMessages.InvalidTourId);
            var tour = _unitOfWork.TourRepository.GetById(tourId);
            if (tour is null) throw new Exception(TourErrorMessages.TourNotFound);

            return tour;
        }

        public List<(TourModel Tour, int TotalBookedSeats)> GetMostBookedTours(int topCount)
        {
            if (topCount <= 0) throw new Exception(TourErrorMessages.InvalidTopCount);

            List<(TourModel Tour, int TotalBookedSeats)> result = new();
            var tours = _unitOfWork.TourRepository.GetAll("Bookings");

            if (tours.Count == 0) throw new Exception(TourErrorMessages.EmptyTourTable);

            foreach (var tour in tours)
            {
                int count = 0;
                foreach (var book in tour.Bookings)
                {
                    if (book.Status == Status.Active) count += book.SeatCount;
                }
                result.Add((tour, count));
            }
            return result.OrderByDescending(x => x.TotalBookedSeats).Take(topCount).ToList();
        }

        public List<TourModel> SearchTours(string keyword)
        {
            var finded = _unitOfWork.TourRepository.Find(x => x.Name.Contains(keyword) || x.Destination.Contains(keyword));
            if (finded.Count == 0) throw new Exception(TourErrorMessages.EmptyTourTable);
            return finded;
        }
        public void Update(int tourId, TourModel tour)
        {
            if (tourId <= 0) throw new Exception(TourErrorMessages.InvalidTourId);
            var oldTour = _unitOfWork.TourRepository.GetById(tourId);
            if (oldTour is null) throw new Exception(TourErrorMessages.TourNotFound);
            if (tour is null) throw new Exception(TourErrorMessages.TourNotFound);

            if (string.IsNullOrWhiteSpace(tour.Name) || tour.Name.Length > 50) throw new Exception(TourErrorMessages.InvalidTourNameException);

            if (string.IsNullOrWhiteSpace(tour.Destination) || tour.Destination.Length > 20) throw new Exception(TourErrorMessages.InvalidTourDestinationException);

            if (tour.StartDate != oldTour.StartDate && tour.StartDate <= DateTime.Now) throw new Exception(TourErrorMessages.InvalidTourStartDateException);

            if (tour.Capacity <= 0) throw new Exception(TourErrorMessages.InvalidTourCapacity);

            if (tour.Price <= 0) throw new Exception(TourErrorMessages.InvalidTourPrice);

            oldTour.Name = tour.Name;
            oldTour.Destination = tour.Destination;
            oldTour.StartDate = tour.StartDate;
            oldTour.Price = tour.Price;
            oldTour.Capacity = tour.Capacity;

            _unitOfWork.TourRepository.Update(oldTour);
            _unitOfWork.SaveChanges();
        }
    }
}

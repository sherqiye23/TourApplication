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

            _unitOfWork.TourRepository.Create(tour);
            _unitOfWork.SaveChanges();
        }
        public void Delete(int tourId)
        {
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
            return finded;
        }
        public List<TourModel> GetAll()
        {
            return _unitOfWork.TourRepository.GetAll();
        }
        public int GetAvailableSeats(int tourId)
        {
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
            var tour = _unitOfWork.TourRepository.GetById(tourId, "Bookings");
            if (tour is null) throw new Exception(TourErrorMessages.TourNotFound);
            return tour;
        }
        public List<(TourModel Tour, int TotalBookedSeats)> GetMostBookedTours(int topCount)
        {
            List<(TourModel Tour, int TotalBookedSeats)> result = new();
            var tours = _unitOfWork.TourRepository.GetAll("Bookings");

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
            return _unitOfWork.TourRepository.Find(x => x.Name.Contains(keyword) || x.Destination.Contains(keyword));
        }
        public void Update(int tourId, TourModel tour)
        {
            var oldTour = _unitOfWork.TourRepository.GetById(tourId, "Bookings");
            if (oldTour is null) throw new Exception(TourErrorMessages.TourNotFound);
            if (tour is null) throw new Exception(TourErrorMessages.TourNotFound);
            int bookedSeats = oldTour.Bookings.Where(x => x.Status == Status.Active).Sum(x => x.SeatCount);

            if (tour.Capacity < bookedSeats)
            {
                throw new Exception(TourErrorMessages.InvalidCapacityUpdate);
            }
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

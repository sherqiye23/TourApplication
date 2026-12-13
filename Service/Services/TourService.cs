using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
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
            if (tour is null) throw new Exception(ErrorMessages.TourNotFound);
            if (tour.Name.Length > 50 || tour.Name.Length == 0) throw new Exception(ErrorMessages.InvalidTourNameException);
            if (tour.Destination.Length > 20 || tour.Destination.Length == 0) 
                throw new Exception(ErrorMessages.InvalidTourDestinationException);
            if (tour.StartDate <= DateTime.Now) throw new Exception(ErrorMessages.InvalidTourStartDateException);
            if (tour.Capacity <= 0) throw new Exception(ErrorMessages.InvalidTourCapacity);
            if (tour.Price < 0) throw new Exception(ErrorMessages.InvalidTourPrice);

            _unitOfWork.TourRepository.Create(tour);
            _unitOfWork.SaveChanges();
        }
        public void Delete(int tourId)
        {
            if (tourId <= 0) throw new Exception(ErrorMessages.InvalidTourId);
            var deletedTour = _unitOfWork.TourRepository.GetById(tourId);
            if (deletedTour is null) throw new Exception(ErrorMessages.TourNotFound);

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
            throw new NotImplementedException();
        }

        public List<TourModel> GetAll()
        {
            var tours = _unitOfWork.TourRepository.GetAll();
            if (tours.Capacity == 0) throw new Exception(ErrorMessages.EmptyTourTable);
            return tours;
        }

        public int GetAvailableSeats(int tourId)
        {
            throw new NotImplementedException();
        }

        public TourModel GetById(int tourId)
        {
            if (tourId <= 0) throw new Exception(ErrorMessages.InvalidTourId);
            var tour = _unitOfWork.TourRepository.GetById(tourId);
            if (tour is null) throw new Exception(ErrorMessages.TourNotFound);

            return tour;
        }

        public List<TourModel> GetMostBookedTours(int topCount)
        {
            throw new NotImplementedException();
        }

        public List<TourModel> SearchTours(string keyword)
        {
            return _unitOfWork.TourRepository.Find(
                x => x.Name.Contains(keyword) || x.Destination.Contains(keyword));
        }
        public void Update(int tourId, TourModel tour)
        {
            if (tourId <= 0) throw new Exception(ErrorMessages.InvalidTourId);
            var oldTour = _unitOfWork.TourRepository.GetById(tourId);
            if (oldTour is null) throw new Exception(ErrorMessages.TourNotFound);
            if (tour is null) throw new Exception(ErrorMessages.TourNotFound);

            if (string.IsNullOrWhiteSpace(tour.Name) || tour.Name.Length > 50) throw new Exception(ErrorMessages.InvalidTourNameException);

            if (string.IsNullOrWhiteSpace(tour.Destination) || tour.Destination.Length > 20) throw new Exception(ErrorMessages.InvalidTourDestinationException);

            if (tour.StartDate != oldTour.StartDate && tour.StartDate <= DateTime.Now) throw new Exception(ErrorMessages.InvalidTourStartDateException);

            if (tour.Capacity <= 0) throw new Exception(ErrorMessages.InvalidTourCapacity);

            if (tour.Price < 0) throw new Exception(ErrorMessages.InvalidTourPrice);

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

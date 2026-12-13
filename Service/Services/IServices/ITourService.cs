using Domain.Models;
using Service.Helpers.Enums;

namespace Service.Services.IServices
{
    public interface ITourService
    {
        void Create(TourModel tour);
        void Update(int tourId, TourModel tour);
        void Delete(int tourId);
        TourModel GetById(int tourId);
        List<TourModel> GetAll();
        List<TourModel> SearchTours(string keyword);
        int GetAvailableSeats(int tourId);
        List<(TourModel Tour, int TotalBookedSeats)> GetMostBookedTours(int topCount);
        List<TourModel> FilterTours(
            string? destination, 
            decimal? minPrice, 
            decimal? maxPrice,
            DateTime? fromDate,
            DateTime? toDate,
            SortType sortType);
    }
}

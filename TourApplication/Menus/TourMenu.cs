using TourApplication.Controllers;
using TourApplication.UI;

namespace TourApplication.Menus
{
    public static class TourMenu
    {
        public static void Run(TourController tours)
        {
            int backNumber = ConsoleUi.Interactive ? 0 : 10;
            var options = new List<MenuOption>
        {
            new(1, "Get all tours", () => tours.GetAllTour()),
            new(2, "Get by id tour", () => tours.GetByIdTour()),
            new(3, "Create tour", () => tours.CreateTour()),
            new(4, "Update tour", () => tours.UpdateTour()),
            new(5, "Delete tour", () => tours.DeleteTour()),
            new(6, "Search Tours", () => tours.SearchTours()),
            new(7, "Filter Tours", () => tours.FilterTours()),
            new(8, "Get Available Seats", () => tours.GetAvailableSeatsTours()),
            new(9, "Get Most Booked Tours", () => tours.GetMostBookedTours()),
            new(backNumber, "Back")
        };

            MenuScreen.Run("Tour", "", options, back: backNumber, pauseAfterAction: true);
        }
    }
}

using TourApplication.Controllers;
using TourApplication.UI;

namespace TourApplication.Menus
{
    public static class BookingMenu
    {
        public static void Run(BookingController bookings, UserController users)
        {
            int backNumber = ConsoleUi.Interactive ? 0 : 10;
            var options = new List<MenuOption>
        {
            new(1, "Get all bookings", () => bookings.GetAllBooking()),
            new(2, "Get by id booking", () => bookings.GetByIdBooking()),
            new(3, "Create Booking", () => bookings.CreateBooking(users.LoggedInUser!.FullName)),
            new(4, "Update booking", () => bookings.UpdateBooking()),
            new(5, "Delete booking", () => bookings.DeleteBooking()),
            new(6, "Search Bookings", () => bookings.SearchBookings()),
            new(7, "Filter Bookings", () => bookings.FilterBookings()),
            new(8, "Get bookings by tour", () => bookings.GetBookingsByTour()),
            new(9, "Cancelled booking status", () => bookings.CancelBooking()),
            new(backNumber, "Back")
        };

            MenuScreen.Run("Booking", "", options, back: backNumber, pauseAfterAction: true);
        }
    }
}

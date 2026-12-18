using TourApplication.Controllers;
using TourApplication.UI;

namespace TourApplication.Menus
{
    public static class MainMenu
    {
        public static void Run(
            TourController tours,
            BookingController bookings,
            UserController users)
        {
            var options = new List<MenuOption>
            {
                //new(1, "Tour", () => TourMenu.Run(tours)),
                //new(2, "Booking", () => BookingMenu.Run(bookings, users)),
                new(3, "Logout")
            };

            MenuScreen.Run(
                "Main Menu",
                $"Welcome, {users.LoggedInUser?.FullName}",
                options,
                back: 3,
                pauseAfterAction: false);
        }
    }
}
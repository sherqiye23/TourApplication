using TourApplication.UI;
using TourApplication.Controllers;

namespace TourApplication.Menus
{
    public static class LoginMenu
    {
        public static void Run(
            TourController tours,
            BookingController bookings,
            UserController users)
        {
            int exitNumber = ConsoleUi.Interactive ? 0 : 3;
            var options = new List<MenuOption>
        {
            new(1, "Login", () => 
            {
                users.Login();
                if (users.LoggedInUser is not null)
                {
                    MainMenu.Run(tours, bookings, users);
                    users.Logout();
                }
            }) { PauseAfterAction = false },
            new(2, "Register", () => users.CreateUser()),
            new(exitNumber, "Exit")
        };

            MenuScreen.Run("Home", "Welcome to Tour Booking System", options, back: exitNumber, pauseAfterAction: true);

            if (ConsoleUi.Interactive)
            {
                Console.Clear();
                ConsoleUi.Heading("Home");
                ConsoleUi.Info("See you next time.");
            }
        }
    }
}

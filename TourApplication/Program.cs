using Repository.Data;
using Repository.Repositories;
using Service.Services;
using TourApplication.Controllers;
using TourApplication.Menus;
using TourApplication.UI;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("!");

using var context = new AppDbContext();
using var unitOfWork = new UnitOfWork(context);
TourService tourService = new TourService(unitOfWork);
BookingService bookingService = new BookingService(unitOfWork);
RegisterService userService = new RegisterService(unitOfWork);

var tours = new TourController(tourService);
var bookings = new BookingController(bookingService, tourService);
var users = new UserController(userService);


// start menu
MenuScreen.Welcome();
LoginMenu.Run(tours, bookings, users);


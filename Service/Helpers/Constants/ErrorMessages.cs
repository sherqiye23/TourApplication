namespace Service.Helpers.Constants
{
    public static class ErrorMessages
    {
        public const string TourNotFound = "Tour not found";
        public const string InvalidTourNameException = "Tour name must be between 1 and 50 characters";
        public const string InvalidTourDestinationException = "Tour destination must be between 1 and 20 characters";
        public const string InvalidTourStartDateException = "Please select a valid start date";
        public const string InvalidTourPrice = "Price cannot be less than 0";
        public const string InvalidTourCapacity = "Capacity must be greater than 0";
        public const string EmptyTourTable = "No Tours";
        

        public const string InvalidTourId = "TourId must be greater than 0.";

        public const string BookingNotFound = "Booking not found";
        public const string LoginError = "E-mail or password is not correct";
        //public const string InvalidPrice = "Price must be greater than zero";
        //public const string InvalidCapacity = "Capacity must be greater than zero";
        //public const string NotEnoughSeats = "Not enough available seats";
    }
}

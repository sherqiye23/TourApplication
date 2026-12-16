namespace Service.Helpers.Constants.Error
{
    public static class BookingErrorMessages
    {
        public const string BookingNotFound = "Booking not found";
        public const string InvalidBookingCustomerNameException = "Customer name is required, go to login";
        public const string InvalidSeatCount = "Seat count must be greater than 0";
        public const string EmptyBookingTable = "No Bookings";
        public const string InvalidBookingId = "BookingId must be greater than 0";
        public const string InvalidBookingCreatedDateFormat = "Invalid date format (dd.mm.yyyy)";
        public const string InvalidFromAndToDate = "From date cannot be greater than to date";


        public static string NotEnoughSeats(int availableSeats)
        {
            return $"Not enough seats. Only {availableSeats} seats available.";
        }
    }
}

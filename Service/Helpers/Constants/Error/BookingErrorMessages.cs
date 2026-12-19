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
        public const string InvalidStatusType = "Invalid status type";
        public const string CancelledBookingUpdate = "Cancelled bookings cannot be updated";
        public const string SeatCountReductionNotAllowed = "Seat count cannot be reduced. Please cancel your booking and create a new one";
        public const string KeywordTooLong = "Keyword cannot exceed 100 characters";
        public const string TourAlreadyStarted = "This tour has already started";

        public static string NotEnoughSeats(int availableSeats)
        {
            return $"Not enough seats. Only {availableSeats} seats available.";
        }
    }
}

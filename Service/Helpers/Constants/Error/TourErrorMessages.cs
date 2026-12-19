namespace Service.Helpers.Constants.Error
{
    public static class TourErrorMessages
    {
        public const string TourNotFound = "Tour not found";
        public const string InvalidTourNameException = "Tour name must be between 1 and 50 characters";
        public const string InvalidTourDestinationException = "Tour destination must be between 1 and 20 characters";
        public const string InvalidTourStartDateException = "Please select a valid start date";
        public const string InvalidTourStartDateFormat = "Invalid date format (dd.mm.yyyy)";
        public const string InvalidFromAndToDate = "From date cannot be greater than to date";
        public const string InvalidTourCapacity = "Capacity must be between 1 and 1000";
        public const string EmptyTourTable = "No Tours";
        public const string InvalidTopCount = "Top count must be greater than 0";
        public const string InvalidTourId = "TourId must be greater than 0";
        public const string InvalidCapacityUpdate = "Tour capacity cannot be less than the number of actively booked seats";
        public const string InvalidMinAndMaxPrice = "Minimum price cannot be greater than maximum price";
        public const string InvalidTourPrice = "Price must be greater than 0, at most 10,000 AZN";
        public const string KeywordTooLong = "Keyword cannot exceed 50 characters";
        public const string DestinationTooLong = "Destination cannot exceed 20 characters";
    }
}

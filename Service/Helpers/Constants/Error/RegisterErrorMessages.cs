namespace Service.Helpers.Constants.Error
{
    public static class RegisterErrorMessages
    {
        public const string InvalidUserId = "UserId must be greater than 0";
        public const string UserNotFound = "User not found";
        public const string EmptyUserTable = "No Users";

        public const string FullNameRequired = "Full name is required";
        public const string EmailRequired = "Email is required";
        public const string EmailAlreadyExists = "Email already exists";
        public const string PasswordRequired = "Password is required";
        public const string ConfirmPasswordRequired = "Password confirmation is required";
        public const string PasswordMismatch = "Passwords do not match";
        public const string LoginError = "Invalid email or password";
        public const string InvalidFullName = "Full name must contain 2 words or more, no digits, and max 100 characters";
        public const string InvalidEmail = "Invalid email format or more than 254 characters";
        public const string InvalidPassword = "Password must contain 8-128 characters, uppercase, lowercase, digit and special character";
        public const string EmailTooLong = "Email cannot exceed 254 characters";
        public const string PasswordTooLong = "Password cannot exceed 128 characters";
    }
}

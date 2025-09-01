namespace StockMarket2026.Constants
{
    public static class AppConstants
    {
        // Validation constants
        public const int MOBILE_NUMBER_LENGTH = 10;
        public const int FCM_TOKEN_MAX_LENGTH = 255;
        public const int OTP_MIN_VALUE = 100000;
        public const int OTP_MAX_VALUE = 999999;

        // Error messages
        public const string MOBILE_REQUIRED = "Mobile number is required";
        public const string MOBILE_INVALID = "Mobile number must be 10 digits only";
        public const string INVALID_OTP = "Invalid OTP or Mobile User Key";
        public const string OTP_FAILED = "OTP verification failed";
        public const string USER_NOT_FOUND = "User not found";
        public const string INVALID_REQUEST = "Invalid request";
        public const string FCM_TOO_LONG = "FCM token too long";

        // Success messages
        public const string OTP_GENERATED = "OTP generated successfully";
        public const string OTP_VERIFIED = "OTP verified successfully";
        public const string USER_REGISTERED = "User registered successfully";
        public const string USER_RETRIEVED = "User details retrieved successfully";
        public const string USER_LOGGED_OUT = "User logged out successfully";
        public const string FCM_UPDATED = "FCM token updated successfully";
    }
}

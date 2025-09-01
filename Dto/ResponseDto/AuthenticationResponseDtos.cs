namespace StockMarket2026.DTOs.ResponseDto
{
    public class LoginResponseDto
    {
        public Guid MobileUserKey { get; set; }
        public string Otp { get; set; }
        public string MobileNumber { get; set; }
        public bool IsExistingUser { get; set; }

    
    }

    public class OtpVerificationResponseDto
    {
        public Guid MobileUserKey { get; set; }
        public string MobileNumber { get; set; }
        public string Otp { get; set; }
        public bool IsVerified { get; set; }

        public bool isExistingUser { get; set; }

        public string UserName { get; set; }
        public string UserEmailId { get; set; }

    }

    public class GetUserRegistrationDetailsResponseDto
    {

        public Guid MobileUserKey { get; set; }
        public string MobileNumber { get; set; }
        public string Otp { get; set; }
        public bool IsVerified { get; set; }
        public string RefCode { get; set; }
        public bool isExistingUser { get; set; }

        public string UserName { get; set; }
        public string UserEmailId { get; set; }
        public string FcmToken { get; set; }


    }

}


using System.ComponentModel.DataAnnotations;

namespace StockMarket2026.DTOs.RequestDto
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Mobile number is required")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Mobile number must be 10 digits")]
        public string MobileNumber { get; set; }
        [Required(ErrorMessage = "CountryCode is required")]
        public string CountryCode { get; set; }
        public string? Version { get; set; }
        public string? FcmToken { get; set; }
        public string? DeviceType { get; set; }
    }


    public class OtpVerificationRequestDto
    {
        [Required(ErrorMessage = "Mobile User Key is required")]
        public Guid MobileUserKey { get; set; }

        [Required(ErrorMessage = "OTP is required")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 digits")]
        public string Otp { get; set; }
    }

    public class UserRegistrationRequestDto
    {

        [Required(ErrorMessage = "Mobile User Key is required")]
        public Guid MobileUserKey { get; set; }

        [Required(ErrorMessage = "UserName is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "UserEmailId is required")]
        public string UserEmailId { get; set; }

        public string RefCode { get; set; }
    }


    public class GetUserRegistrationDetailsRequestDto
    {
        [Required(ErrorMessage = "Mobile User Key is required")]
        public Guid MobileUserKey { get; set; }
    }

    public class UpdateFcmTokenRequestDto
    {
        [Required(ErrorMessage = "Mobile User Key is required")]
        public Guid MobileUserKey { get; set; }
        [Required(ErrorMessage = "FcmToken is required")]
        public string FcmToken { get; set; }

        public string Version { get; set; }

        public string DeviceType { get; set; }
    }


}

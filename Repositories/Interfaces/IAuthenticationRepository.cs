

using StockMarket2026.DTOs.RequestDto;
using StockMarket2026.DTOs.ResponseDto;
using StockMarket2026.Models.MobileUser;

namespace StockMarket2026.Repository
{
    public interface IAuthenticationRepository
    {
        Task<MobileUser?> GetOtp(MobileUser mobileUser);
        Task<MobileUser?> GetUserByMobileNumberAsync(string mobileNumber);
        Task<OtpVerificationResponseDto> VerifyOtpAsync(OtpVerificationRequestDto otpVerificationRequestDto);
        Task<GetUserRegistrationDetailsResponseDto> RegisterUserDetailsAsync(UserRegistrationRequestDto userRegistrationRequestDto);
        Task<GetUserRegistrationDetailsResponseDto> GetUserDetailsAsync(GetUserRegistrationDetailsRequestDto getUserRegistrationDetailsRequestDto);

        Task<bool> AccountLogoutAsync(Guid MobileuserKey);

        Task<bool> UpdateFcmTokenAsync(UpdateFcmTokenRequestDto updateFcmTokenRequestDto);


       
    }
}
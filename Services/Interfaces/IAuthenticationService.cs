
using StockMarket2026.DTOs.RequestDto;
using StockMarket2026.DTOs.ResponseDto;
using StockMarket2026.Models.CommonResponseModel;
using StockMarket2026.Models.MobileUser;


namespace StockMarket2026.Services
{
    public interface IAuthenticationService
    {
        Task<CommonResponseModel<LoginResponseDto>> GetOtpAsync(LoginRequestDto loginRequestDto);
        Task<CommonResponseModel<OtpVerificationResponseDto>> VerifyOtpAsync(OtpVerificationRequestDto otpVerificationRequestDto);

        Task<CommonResponseModel<GetUserRegistrationDetailsResponseDto>> RegisterUserAsync(UserRegistrationRequestDto userRegistrationRequestDto);

        Task<CommonResponseModel<GetUserRegistrationDetailsResponseDto>> GetUserDetailsAsync(GetUserRegistrationDetailsRequestDto getUserRegistrationDetailsRequestDto);

        Task<CommonResponseModel<bool>> AccountLogoutAsync(Guid mobileUserKey);

        Task<CommonResponseModel<bool>> UpdateFcmTokenAsync(UpdateFcmTokenRequestDto updateFcmTokenRequestDto);


    }

}
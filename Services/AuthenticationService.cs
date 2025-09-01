
using StockMarket2026.DTOs.RequestDto;
using StockMarket2026.DTOs.ResponseDto;
using StockMarket2026.Models.CommonResponseModel;
using StockMarket2026.Models.MobileUser;
using StockMarket2026.Repository;

namespace StockMarket2026.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IAuthenticationRepository _authenticationRepository;

        public AuthenticationService(IAuthenticationRepository authenticationRepository)
        {
            _authenticationRepository = authenticationRepository;
        }

        public async Task<CommonResponseModel<LoginResponseDto>> GetOtpAsync(LoginRequestDto loginRequestDto)
        {
            try
            {
                var existingUser = await _authenticationRepository
                        .GetUserByMobileNumberAsync(loginRequestDto.MobileNumber);

                var otp = OtpGenerator.Generate();
                var mobileUserKey = existingUser?.MobileUserKey ?? Guid.NewGuid();

                var userEntity = new MobileUser
                {
                    MobileUserKey = mobileUserKey,
                    MobileNumber = loginRequestDto.MobileNumber,
                    Otp = otp.ToString(),
                    FcmToken = loginRequestDto.FcmToken,
                    Version = loginRequestDto.Version,
                    DeviceType = loginRequestDto.DeviceType,
                    CountryCode = loginRequestDto.CountryCode
                };


                // Repository handles DB insert/update
                var savedUser = await _authenticationRepository.GetOtp(userEntity);
                var response = new LoginResponseDto
                {
                    MobileUserKey = savedUser.MobileUserKey,
                    MobileNumber = savedUser.MobileNumber,
                    Otp = savedUser.Otp,
                    IsExistingUser = savedUser.IsExistingUser
                };


                return CommonResponseModel<LoginResponseDto>.Success("OTP generated successfully", response);
            }
            catch (Exception ex)
            {
                return CommonResponseModel<LoginResponseDto>.InternalServerError($"Error generating OTP {ex}");
            }
        }


        public async Task<CommonResponseModel<OtpVerificationResponseDto>> VerifyOtpAsync(OtpVerificationRequestDto otpVerificationRequestDto)
        {
            try
            {
                var user = await _authenticationRepository.VerifyOtpAsync(otpVerificationRequestDto);

                if (user == null)
                    return CommonResponseModel<OtpVerificationResponseDto>.Unauthorized("OTP verification failed");

                var response = new OtpVerificationResponseDto
                {
                    IsVerified = user.IsVerified,
                    Otp = user.Otp,
                    MobileUserKey = user.MobileUserKey,
                    UserName = user.UserName, // Replace with actual data from DB
                    UserEmailId = user.UserEmailId,
                    MobileNumber = user.MobileNumber,// Replace with actual data from DB
                    isExistingUser = user.isExistingUser,

                };

                return CommonResponseModel<OtpVerificationResponseDto>.Success("OTP verified successfully", response);
            }
            catch (Exception ex)
            {
                return CommonResponseModel<OtpVerificationResponseDto>.InternalServerError($"Error verifying OTP {ex}");
            }
        }

        public async Task<CommonResponseModel<GetUserRegistrationDetailsResponseDto>> RegisterUserAsync(UserRegistrationRequestDto userRegistrationRequestDto)
        {
            try
            {
                var isRegistered = await _authenticationRepository.RegisterUserDetailsAsync(userRegistrationRequestDto);

                return CommonResponseModel<GetUserRegistrationDetailsResponseDto>.Success("User registered successfully", isRegistered);
            }
            catch (Exception ex)
            {
                return CommonResponseModel<GetUserRegistrationDetailsResponseDto>.InternalServerError($"Error registering user {ex}");
            }
        }

        public async Task<CommonResponseModel<GetUserRegistrationDetailsResponseDto>> GetUserDetailsAsync(GetUserRegistrationDetailsRequestDto requestDto)
        {
            try
            {
                var userDetails = await _authenticationRepository.GetUserDetailsAsync(requestDto);

                if (userDetails == null)
                    return CommonResponseModel<GetUserRegistrationDetailsResponseDto>.NotFound("User not found");

                var response = new GetUserRegistrationDetailsResponseDto
                {
                    MobileUserKey = userDetails.MobileUserKey,
                    MobileNumber = userDetails.MobileNumber, // Replace with actual data from DB
                    RefCode = userDetails.RefCode, // Replace with actual data from DB
                    UserName = userDetails.UserName, // Replace with actual data from DB
                    UserEmailId = userDetails.UserEmailId,
                    isExistingUser = userDetails.isExistingUser,
                    IsVerified = userDetails.IsVerified,
                    FcmToken = userDetails.FcmToken // Replace with actual data from DB
                };

                return CommonResponseModel<GetUserRegistrationDetailsResponseDto>.Success("User details retrieved successfully", response);
            }
            catch (Exception ex)
            {
                return CommonResponseModel<GetUserRegistrationDetailsResponseDto>.InternalServerError($"Error retrieving user details {ex}");
            }
        }


        public async Task<CommonResponseModel<bool>> AccountLogoutAsync(Guid mobileUserKey)
        {
            try
            {
                if (mobileUserKey == Guid.Empty)
                    return CommonResponseModel<bool>.BadRequestBody("Invalid Mobile User Key");

                var result = await _authenticationRepository.AccountLogoutAsync(mobileUserKey);

                if (!result)
                    return CommonResponseModel<bool>.NotFound("User not found or already logged out");

                return CommonResponseModel<bool>.Success("User logged out successfully", true);
            }
            catch (Exception ex)
            {
                return CommonResponseModel<bool>.InternalServerError($"Error retrieving user details {ex}");
            }
        }


        // Method to update FCM token
        public async Task<CommonResponseModel<bool>> UpdateFcmTokenAsync(UpdateFcmTokenRequestDto updateFcmTokenRequestDto)
        {
            try
            {
                var result = await _authenticationRepository.UpdateFcmTokenAsync(updateFcmTokenRequestDto);
                if (!result)
                    return CommonResponseModel<bool>.NotFound("User not found");

                return CommonResponseModel<bool>.Success("FCM token updated successfully", true);
            }
            catch (Exception ex)
            {
                return CommonResponseModel<bool>.InternalServerError($"Error retrieving user details {ex}");
            }
        }


    }
}

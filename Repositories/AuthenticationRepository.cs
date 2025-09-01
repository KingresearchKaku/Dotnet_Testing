
using Microsoft.EntityFrameworkCore;
using StockMarket2026.DTOs.RequestDto;
using StockMarket2026.DTOs.ResponseDto;
using StockMarket2026.Models.MobileUser;


namespace StockMarket2026.Repository
{
    public class AuthenticationRepository : IAuthenticationRepository
    {

        private readonly AppDbContext _context;

        public AuthenticationRepository(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GetOtp method to handle both new and existing users
        public async Task<MobileUser?> GetOtp(MobileUser mobileUser)
        {

            var user = await _context.MobileUser
               .FirstOrDefaultAsync(x => x.MobileNumber == mobileUser.MobileNumber && !x.IsDeleted);

            if (user != null)
            {
                user.Otp = mobileUser.Otp;
                user.UpdatedAt = DateTime.Now;
                user.LastLoginTime = DateTime.Now;
                user.OtpRetrivalCount += 1;
                user.IsExistingUser = true;
                user.FcmToken = mobileUser.FcmToken;
                user.Version = mobileUser.Version;
                user.DeviceType = mobileUser.DeviceType;
                user.CountryCode = mobileUser.CountryCode;
                _context.MobileUser.Update(user);
                await _context.SaveChangesAsync();
                return user;
            }
            else
            {
                var newUser = new MobileUser
                {

                    MobileNumber = mobileUser.MobileNumber,
                    IsOtpVerified = false,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    LastLoginTime = DateTime.Now,
                    LastLogoutTime = DateTime.Now,
                    OtpRetrivalCount = 1,
                    IsExistingUser = false,
                    FcmToken = mobileUser.FcmToken,
                    Version = mobileUser.Version,
                    DeviceType = mobileUser.DeviceType,
                    Otp = mobileUser.Otp,
                    CountryCode = mobileUser.CountryCode
                };
                await _context.MobileUser.AddAsync(newUser);
                await _context.SaveChangesAsync();

                return newUser;
            }



        }







        // ✅ GetUserByMobileNumberAsync method to retrieve user by mobile number   
        public async Task<MobileUser?> GetUserByMobileNumberAsync(string mobileNumber)
        {
            return await _context.MobileUser.AsNoTracking().FirstOrDefaultAsync(x => x.MobileNumber == mobileNumber);
        }



        // ✅ VerifyOtpAsync method to verify OTP and update user status
        public async Task<OtpVerificationResponseDto> VerifyOtpAsync(OtpVerificationRequestDto otpVerificationRequestDto)
        {

            var user = await _context.MobileUser
              .FirstOrDefaultAsync(x => x.MobileUserKey == otpVerificationRequestDto.MobileUserKey && x.Otp == otpVerificationRequestDto.Otp);
            if (user == null)
            {
                return null;
            }

            // ✅ Update user status
            user.IsOtpVerified = true;
            user.UpdatedAt = DateTime.Now;
            user.IsExistingUser = user.UserName != null ? true : false;
            await _context.SaveChangesAsync();

            // ✅ Return mapped DTO only
            return new OtpVerificationResponseDto
            {
                MobileUserKey = user.MobileUserKey,
                MobileNumber = user.MobileNumber,
                UserName = user.UserName,
                UserEmailId = user.UserEmailId,
                Otp = user.Otp,
                isExistingUser = user.IsExistingUser,
                IsVerified = true,

            };


        }


        // ✅ RegisterUserDetailsAsync method to register user details
        public async Task<GetUserRegistrationDetailsResponseDto> RegisterUserDetailsAsync(UserRegistrationRequestDto userRegistrationRequestDto)
        {

            var user = await _context.MobileUser
               .FirstOrDefaultAsync(x => x.MobileUserKey == userRegistrationRequestDto.MobileUserKey);

            if (user == null)
            {
                return null;
            }

            // ✅ Update user details
            user.UserName = userRegistrationRequestDto.UserName;
            user.UserEmailId = userRegistrationRequestDto.UserEmailId;
            user.RefCode = userRegistrationRequestDto.RefCode;
            user.IsExistingUser = true; // Assuming this is a new registration
            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            // ✅ Return mapped DTO only
            return new GetUserRegistrationDetailsResponseDto
            {
                MobileUserKey = user.MobileUserKey,
                MobileNumber = user.MobileNumber,
                UserName = user.UserName,
                UserEmailId = user.UserEmailId,
                isExistingUser = user.IsExistingUser,
                IsVerified = user.IsOtpVerified,
                FcmToken = user.FcmToken,
                RefCode = user.RefCode,
                Otp=user.Otp
            };

        }


        // ✅ GetUserDetailsAsync method to retrieve user details
        public async Task<GetUserRegistrationDetailsResponseDto> GetUserDetailsAsync(GetUserRegistrationDetailsRequestDto getUserRegistrationDetailsRequestDto)
        {
            var user = await _context.MobileUser
                  .FirstOrDefaultAsync(x => x.MobileUserKey == getUserRegistrationDetailsRequestDto.MobileUserKey);
            if (user == null)
            {
                return null;
            }
            return new GetUserRegistrationDetailsResponseDto
            {
                MobileUserKey = user.MobileUserKey,
                MobileNumber = user.MobileNumber,
                UserName = user.UserName,
                UserEmailId = user.UserEmailId,
                isExistingUser = user.IsExistingUser,
                IsVerified = user.IsOtpVerified,
                RefCode = user.RefCode,
                FcmToken = user.FcmToken
            };
        }


        // ✅ AccountLogoutAsync method to handle user logout
        public async Task<bool> AccountLogoutAsync(Guid mobileUserKey)
        {
            var user = await _context.MobileUser
                  .FirstOrDefaultAsync(x => x.MobileUserKey == mobileUserKey && !x.IsDeleted);

            if (user == null)
            {
                return false; // User not found
            }
            // ✅ Update user status
            user.FcmToken = null; // Clear FCM token
            user.LastLogoutTime = DateTime.Now;
            user.OtpRetrivalCount = 0; // Reset OTP retrieval count
            user.IsOtpVerified = false;
            user.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true; // Logout successful 

        }

        // ✅ UpdateFcmTokenAsync method to update FCM token
        public async Task<bool> UpdateFcmTokenAsync(UpdateFcmTokenRequestDto updateFcmTokenRequestDto)
        {
            var user = await _context.MobileUser
                        .FirstOrDefaultAsync(x => x.MobileUserKey == updateFcmTokenRequestDto.MobileUserKey && !x.IsDeleted);
            if (user == null)
            {
                return false; // User not found
            }
            user.FcmToken = updateFcmTokenRequestDto.FcmToken;
            user.Version = updateFcmTokenRequestDto.Version;
            user.DeviceType = updateFcmTokenRequestDto.DeviceType;
            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true; // FCM token updated successfully
        }




        //------------------------------------------------------------------Code For Login Site---------------------------------------------------------------------



    }
}
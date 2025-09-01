using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using StockMarket2026.DTOs.RequestDto;
using StockMarket2026.DTOs.ResponseDto;
using StockMarket2026.Models.CommonResponseModel;
using StockMarket2026.Models.MobileUser;
using StockMarket2026.Services;
namespace StockMarket2026.Controllers


{
    [ApiController]
    [Route("[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;


        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;

        }
        // Endpoint to handle user login and OTP generation
        [HttpGet("Login")] 
        public async Task<IActionResult> GetOtp([FromQuery] LoginRequestDto loginRequestDto)
        {
            var response = await _authenticationService.GetOtpAsync(loginRequestDto);
            if (response.StatusCode != 200 || response.Data == null)
            {
                return NotFound(response.Message);
            }
            return Ok(response);
        }

        // Endpoint to verify OTP
        [HttpGet("VerifyOtp")]
        public async Task<IActionResult> VerifyOtp([FromQuery]OtpVerificationRequestDto request)
        {
            var response = await _authenticationService.VerifyOtpAsync(request);
            return Ok(response);
        }


        // Endpoint to handle user registration
        [HttpPost("UserRegistration")]
        public async Task<IActionResult> UserRegistration(UserRegistrationRequestDto request)
        {
            var response = await _authenticationService.RegisterUserAsync(request);
            return Ok(response);
        }

        // Endpoint to get user details
        [HttpGet("GetUserDetails")]
        public async Task<IActionResult> GetUserDetails([FromQuery] GetUserRegistrationDetailsRequestDto request)
        {
            var response = await _authenticationService.GetUserDetailsAsync(request);
            return Ok(response);
        }

        // Endpoint to handle user logout
        [HttpGet("AccountLogout")]
        public async Task<IActionResult> AccountLogout([FromQuery] Guid mobileUserKey)
        {
            var response = await _authenticationService.AccountLogoutAsync(mobileUserKey);
            return Ok(response);

        }

        // Update FCM Token
        [HttpPost("UpdateFcmToken")]
        public async Task<IActionResult> UpdateFcmToken([FromBody]UpdateFcmTokenRequestDto request)
        {
            var response = await _authenticationService.UpdateFcmTokenAsync(request);
            return Ok(response);
        }


    }
}
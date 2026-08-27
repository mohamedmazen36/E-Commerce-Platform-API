using ECommercePlatform.Business.DTOs.Auth;
using ECommercePlatform.Business.DTOs.User;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // ==================================================
        // Register
        // ==================================================

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequestDto dto)
        {
            if (dto == null)
                return BadRequest(new
                {
                    message = "Invalid registration data."
                });

            var result =
                await _authService.RegisterAsync(dto);

            if (result == null)
                return BadRequest(new
                {
                    message = "Email already exists or registration data is invalid."
                });

            return Ok(result);
        }

        // ==================================================
        // Login
        // ==================================================

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequestDto dto)
        {
            if (dto == null)
                return BadRequest(new
                {
                    message = "Invalid login data."
                });

            var result =
                await _authService.LoginAsync(dto);

            if (result == null)
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });

            return Ok(result);
        }

        // ==================================================
        // Refresh Token
        // ==================================================

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(
            [FromBody] RefreshTokenRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.RefreshToken))
                return BadRequest(new
                {
                    message = "Refresh token is required."
                });

            var result =
                await _authService.RefreshTokenAsync(dto);

            if (result == null)
                return Unauthorized(new
                {
                    message = "Invalid or expired refresh token."
                });

            return Ok(result);
        }

        // ==================================================
        // Revoke Refresh Token
        // ==================================================

        [HttpPost("revoke-refresh-token")]
        public async Task<IActionResult> RevokeRefreshToken(
            [FromBody] RefreshTokenRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.RefreshToken))
                return BadRequest(new
                {
                    message = "Refresh token is required."
                });

            var result =
                await _authService.RevokeRefreshTokenAsync(dto);

            if (!result)
                return BadRequest(new
                {
                    message = "Invalid or already revoked refresh token."
                });

            return Ok(new
            {
                message = "Refresh token revoked successfully."
            });
        }
       
        // ==================================================
        // Forgot Password
        // ==================================================

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
            [FromBody] ForgotPasswordRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest(new
                {
                    message = "Email is required."
                });

            var result =
                await _authService.ForgotPasswordAsync(
                    dto.Email);

            if (!result)
                return BadRequest(new
                {
                    message = "Unable to create password reset token."
                });

            return Ok(new
            {
                message = "Password reset token created successfully."
            });
        }

        // ==================================================
        // Reset Password
        // ==================================================

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Token) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
                return BadRequest(new
                {
                    message = "Token and new password are required."
                });

            var result =
                await _authService.ResetPasswordAsync(dto);

            if (!result)
                return BadRequest(new
                {
                    message = "Invalid, expired, or already used reset token."
                });

            return Ok(new
            {
                message = "Password reset successfully."
            });
        }


        // ==================================================
        // Send Email Verification
        // ==================================================

        [HttpPost("send-email-verification")]
        public async Task<IActionResult> SendEmailVerification(
            [FromBody] SendEmailVerificationRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest(new
                {
                    message = "Email is required."
                });

            var result =
                await _authService.SendEmailVerificationAsync(
                    dto.Email);

            if (!result)
                return BadRequest(new
                {
                    message = "Unable to create email verification token."
                });

            return Ok(new
            {
                message = "Email verification token created successfully."
            });
        }

        // ==================================================
        // Verify Email
        // ==================================================

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail(
            [FromBody] VerifyEmailRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Token))
                return BadRequest(new
                {
                    message = "Verification token is required."
                });

            var result =
                await _authService.VerifyEmailAsync(dto);

            if (!result)
                return BadRequest(new
                {
                    message = "Invalid, expired, or already used verification token."
                });

            return Ok(new
            {
                message = "Email verified successfully."
            });
        }
        // ==================================================
        // Logout
        // ==================================================

        [HttpPost("logout")]
        [Authorize]

        public async Task<IActionResult> Logout(
            [FromBody] RefreshTokenRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.RefreshToken))
                return BadRequest(new
                {
                    message = "Refresh token is required."
                });

            var result =
                await _authService.RevokeRefreshTokenAsync(dto);

            if (!result)
                return BadRequest(new
                {
                    message = "Invalid or already revoked refresh token."
                });

            return Ok(new
            {
                message = "Logged out successfully."
            });
        }
    }
}
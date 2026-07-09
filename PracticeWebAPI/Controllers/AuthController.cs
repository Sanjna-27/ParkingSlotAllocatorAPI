using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Services;

namespace ParkingSlotAllocatorAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(
            AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(
            [FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result =
                await _authService.RegisterUser(request);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login(
        [FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result =
                await _authService.LoginUser(request);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)

        {
            var response =
                await _authService.ResetPassword(request);

            return Ok(response);
        }

        // ==========================================================
        // Logout User
        // ==========================================================

        [Authorize]
        [HttpPost("Logout")]
        public IActionResult Logout()
        {
            var response = _authService.LogoutUser();

            return Ok(response);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)

        {
            var response =
                await _authService.ForgotPassword(request);

            return Ok(response);
        }
    }
}
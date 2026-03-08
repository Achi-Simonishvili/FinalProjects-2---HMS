using HMS.Application.Common;
using HMS.Application.DTOs.Auth;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HMS.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        { _authService = authService; }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequestDto dto)
        {
            await _authService.RegisterGuestAsync(dto);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Registered successfully as Guest."
            });
        }

        [HttpPost("register-manager")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RegisterManager(
            [FromBody] RegisterRequestDto dto,
            [FromQuery] Guid hotelId)
        {
            await _authService.RegisterManagerAsync(dto, hotelId);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Manager registered successfully."
            });
        }

        [HttpPost("register-admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RegisterAdmin(
            [FromBody] RegisterRequestDto dto)
        {
            await _authService.RegisterAdminAsync(dto);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Admin registered successfully."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequestDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Login successful.",
                Result = result
            });
        }
    }
}

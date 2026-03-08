using HMS.Application.Common;
using HMS.Application.DTOs.Guests;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HMS.API.Controllers
{
    [Route("api/guests")]
    [ApiController]
    [Authorize]
    public class GuestsController : ControllerBase
    {
        private readonly IGuestService _guestService;

        public GuestsController(IGuestService guestService)
        {
            _guestService = guestService;
        }

        [HttpGet("{guestId}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetById(int guestId)
        {
            var result = await _guestService.GetByIdAsync(guestId);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Guest retrieved.",
                Result = result
            });
        }

        [HttpPut]
        [Authorize(Roles = "Admin,Guest")]
        public async Task<IActionResult> Update([FromBody] UpdateGuestDto dto)
        {
            await _guestService.UpdateAsync(dto);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Guest updated."
            });
        }

        [HttpDelete("{guestId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int guestId)
        {
            await _guestService.DeleteAsync(guestId);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Guest deleted."
            });
        }
    }
}
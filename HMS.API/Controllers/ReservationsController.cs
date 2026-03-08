using HMS.Application.Common;
using HMS.Application.DTOs.Reservations;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HMS.API.Controllers
{
    [Route("api/reservations")]
    [ApiController]
    [Authorize]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationService _reservationService;
        public ReservationsController(IReservationService reservationService)
        { _reservationService = reservationService; }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? hotelId,
            [FromQuery] int? guestId,
            [FromQuery] Guid? roomId,
            [FromQuery] DateTime? date,
            [FromQuery] bool activeOnly = false)
        {
            var result = await _reservationService
                .GetAllAsync(hotelId, guestId, roomId, date, activeOnly);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Reservations retrieved.",
                Result = result
            });
        }

        [HttpPut]
        [Authorize(Roles = "Guest")]
        public async Task<IActionResult> Update(
            [FromBody] UpdateReservationDto dto)
        {
            await _reservationService.UpdateAsync(dto);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Reservation updated."
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _reservationService.DeleteAsync(id);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Reservation cancelled."
            });
        }
    }
}

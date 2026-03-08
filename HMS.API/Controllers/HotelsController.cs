using HMS.Application.Common;
using HMS.Application.DTOs.Hotels;
using HMS.Application.DTOs.Managers;
using HMS.Application.DTOs.Reservations;
using HMS.Application.DTOs.Rooms;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HMS.API.Controllers
{
    [Route("api/hotels")]
    [ApiController]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelService _hotelService;
        private readonly IRoomService _roomService;
        private readonly IManagerService _managerService;
        private readonly IReservationService _reservationService;

        public HotelsController(
            IHotelService hotelService,
            IRoomService roomService,
            IManagerService managerService,
            IReservationService reservationService)
        {
            _hotelService = hotelService;
            _roomService = roomService;
            _managerService = managerService;
            _reservationService = reservationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string country,
            [FromQuery] string city,
            [FromQuery] int? rating,
            [FromQuery] int? page,
            [FromQuery] int? size)
        {
            var (hotels, total) = await _hotelService
                .GetAllAsync(country, city, rating, page, size);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Hotels retrieved.",
                Result = new { Hotels = hotels, TotalCount = total }
            });
        }

        [HttpGet("{hotelId}")]
        public async Task<IActionResult> GetById(Guid hotelId)
        {
            var result = await _hotelService.GetByIdAsync(hotelId);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Hotel retrieved.",
                Result = result
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] CreateHotelDto dto)
        {
            await _hotelService.CreateAsync(dto);
            return StatusCode(201, new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.Created,
                Message = "Hotel created successfully."
            });
        }

        [HttpPut]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Update(
            [FromBody] UpdateHotelDto dto)
        {
            await _hotelService.UpdateAsync(dto);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = $"Hotel {dto.Id} updated."
            });
        }

        [HttpDelete("{hotelId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid hotelId)
        {
            await _hotelService.DeleteAsync(hotelId);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = $"Hotel {hotelId} deleted."
            });
        }

        [HttpGet("{hotelId}/rooms")]
        public async Task<IActionResult> GetRooms(
            Guid hotelId,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] DateTime? date)
        {
            var result = await _roomService
                .GetAvailableRoomsAsync(minPrice, maxPrice, date);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Rooms retrieved.",
                Result = result
            });
        }

        [HttpGet("{hotelId}/rooms/{roomId}")]
        public async Task<IActionResult> GetRoom(
            Guid hotelId, Guid roomId)
        {
            var result = await _roomService.GetByIdAsync(roomId);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Room retrieved.",
                Result = result
            });
        }

        [HttpPost("{hotelId}/rooms")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> AddRoom(
            Guid hotelId,
            [FromBody] CreateRoomDto dto)
        {
            var roomDto = new CreateRoomDto(dto.Name, dto.Price, hotelId);
            await _roomService.CreateAsync(roomDto);
            return StatusCode(201, new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.Created,
                Message = "Room added successfully."
            });
        }

        [HttpPut("{hotelId}/rooms")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateRoom(
            Guid hotelId,
            [FromBody] UpdateRoomDto dto)
        {
            await _roomService.UpdateAsync(dto);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Room updated."
            });
        }

        [HttpDelete("{hotelId}/rooms/{roomId}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeleteRoom(
            Guid hotelId, Guid roomId)
        {
            await _roomService.DeleteAsync(roomId);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Room deleted."
            });
        }

        [HttpGet("{hotelId}/managers")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetManagers(Guid hotelId)
        {
            var result = await _managerService.GetByHotelAsync(hotelId);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Managers retrieved.",
                Result = result
            });
        }

        [HttpPost("{hotelId}/managers")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddManager(
            Guid hotelId,
            [FromBody] CreateManagerDto dto)
        {
            var managerDto = new CreateManagerDto(
                dto.FirstName, dto.LastName, dto.PersonalNumber,
                dto.Email, dto.PhoneNumber, hotelId);
            await _managerService.CreateAsync(managerDto);
            return StatusCode(201, new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.Created,
                Message = "Manager added successfully."
            });
        }

        [HttpPut("{hotelId}/managers")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateManager(
            Guid hotelId,
            [FromBody] UpdateManagerDto dto)
        {
            await _managerService.UpdateAsync(dto);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Manager updated."
            });
        }

        [HttpDelete("{hotelId}/managers/{managerId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteManager(
            Guid hotelId, int managerId)
        {
            await _managerService.DeleteAsync(managerId);
            return Ok(new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Manager deleted."
            });
        }

        [HttpPost("{hotelId}/reservations")]
        [Authorize(Roles = "Guest")]
        public async Task<IActionResult> CreateReservation(
            Guid hotelId,
            [FromBody] CreateReservationDto dto)
        {
            var guestIdClaim = User.FindFirst("guestId")?.Value;
            if (!int.TryParse(guestIdClaim, out int guestId))
                throw new HMS.Application.Common.Exceptions.BadRequestException(
                    "Guest profile not found in token.");

            await _reservationService.CreateAsync(dto, guestId);
            return StatusCode(201, new CommonResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.Created,
                Message = "Reservation created successfully."
            });
        }
    }
}
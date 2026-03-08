using HMS.Application.DTOs.Rooms;

namespace HMS.Application.DTOs.Hotels
{
    public record HotelDetailsDto(
        Guid Id,
        string Name,
        int Rating,
        string Country,
        string City,
        string Address,
        List<RoomDto> Rooms
    );
}
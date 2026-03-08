namespace HMS.Application.DTOs.Rooms
{
    public record CreateRoomDto(
        string Name,
        decimal Price,
        Guid HotelId
    );
}
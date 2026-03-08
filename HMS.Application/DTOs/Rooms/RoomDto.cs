namespace HMS.Application.DTOs.Rooms
{
    public record RoomDto(
        Guid Id,
        string Name,
        decimal Price,
        Guid HotelId
    );
}
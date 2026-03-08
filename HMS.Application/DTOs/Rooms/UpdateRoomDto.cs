namespace HMS.Application.DTOs.Rooms
{
    public record UpdateRoomDto(
        Guid Id,
        string Name,
        decimal Price
    );
}
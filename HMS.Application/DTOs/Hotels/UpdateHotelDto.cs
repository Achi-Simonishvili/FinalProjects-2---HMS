namespace HMS.Application.DTOs.Hotels
{
    public record UpdateHotelDto(
        Guid Id,
        string Name,
        int Rating,
        string Country,
        string City,
        string Address
    );
}
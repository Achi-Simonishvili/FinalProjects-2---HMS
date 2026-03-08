namespace HMS.Application.DTOs.Hotels
{
    public record CreateHotelDto(
        string Name,
        int Rating,
        string Country,
        string City,
        string Address
    );
}
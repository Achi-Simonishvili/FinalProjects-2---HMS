namespace HMS.Application.DTOs.Hotels
{
    public record HotelDto(
        Guid Id, 
        string Name, 
        int Rating, 
        string Country, 
        string City
    );
}

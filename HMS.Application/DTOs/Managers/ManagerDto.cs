namespace HMS.Application.DTOs.Managers
{
    public record ManagerDto(
        int Id,
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber,
        Guid HotelId
    );
}
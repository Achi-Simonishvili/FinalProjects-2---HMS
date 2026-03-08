namespace HMS.Application.DTOs.Managers
{
    public record CreateManagerDto(
        string FirstName,
        string LastName,
        string PersonalNumber,
        string Email,
        string PhoneNumber,
        Guid HotelId
    );
}
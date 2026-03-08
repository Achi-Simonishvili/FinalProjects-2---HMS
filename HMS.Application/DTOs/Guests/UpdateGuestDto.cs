namespace HMS.Application.DTOs.Guests
{
    public record UpdateGuestDto(
        int Id,
        string FirstName,
        string LastName,
        string PersonalNumber,
        string PhoneNumber
    );
}
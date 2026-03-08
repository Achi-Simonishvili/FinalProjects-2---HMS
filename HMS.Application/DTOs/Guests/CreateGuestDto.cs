namespace HMS.Application.DTOs.Guests
{
    public record CreateGuestDto(
        string FirstName,
        string LastName,
        string PersonalNumber,
        string PhoneNumber
    );
}
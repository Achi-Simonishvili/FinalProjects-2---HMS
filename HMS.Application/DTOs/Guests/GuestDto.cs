namespace HMS.Application.DTOs.Guests
{
    public record GuestDto(
        int Id,
        string FirstName,
        string LastName,
        string PersonalNumber,
        string PhoneNumber
    );
}
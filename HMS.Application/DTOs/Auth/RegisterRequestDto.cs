namespace HMS.Application.DTOs.Auth
{
    public record RegisterRequestDto(
        string Email, 
        string Password, 
        string FullName,
        string PersonalNumber,
        string PhoneNumber
    );
}
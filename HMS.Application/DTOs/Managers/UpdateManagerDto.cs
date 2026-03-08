namespace HMS.Application.DTOs.Managers
{
    public record UpdateManagerDto(
        int Id,
        string FirstName,
        string LastName,
        string PhoneNumber
    );
}
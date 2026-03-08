namespace HMS.Application.DTOs.Auth
{
    public record LoginRequestDto(
        string UserName, 
        string Password
    );
}

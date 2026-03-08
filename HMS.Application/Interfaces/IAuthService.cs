using HMS.Application.DTOs.Auth;

namespace HMS.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterGuestAsync(RegisterRequestDto dto);
        Task<string> RegisterManagerAsync(RegisterRequestDto dto, Guid hotelId);
        Task<string> RegisterAdminAsync(RegisterRequestDto dto);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    }
}

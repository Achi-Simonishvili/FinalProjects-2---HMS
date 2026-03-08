using HMS.Application.DTOs.Guests;

namespace HMS.Application.Interfaces
{
    public interface IGuestService
    {
        Task<GuestDto> GetByIdAsync(int guestId);
        Task<int> CreateAsync(CreateGuestDto dto);
        Task<int> UpdateAsync(UpdateGuestDto dto);
        Task<int> DeleteAsync(int guestId);
    }
}

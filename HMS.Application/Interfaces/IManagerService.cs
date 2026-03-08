using HMS.Application.DTOs.Managers;

namespace HMS.Application.Interfaces
{
    public interface IManagerService
    {
        Task<List<ManagerDto>> GetByHotelAsync(Guid hotelId);
        Task<int> CreateAsync(CreateManagerDto dto);
        Task<int> UpdateAsync(UpdateManagerDto dto);
        Task<int> DeleteAsync(int managerId);
    }
}

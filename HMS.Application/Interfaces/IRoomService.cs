using HMS.Application.DTOs.Rooms;

namespace HMS.Application.Interfaces
{
    public interface IRoomService
    {
        Task<RoomDto> GetByIdAsync(Guid roomId);
        Task<List<RoomDto>> GetAvailableRoomsAsync(decimal? min, decimal? max, DateTime? date);
        Task<int> CreateAsync(CreateRoomDto dto);
        Task<int> UpdateAsync(UpdateRoomDto dto);
        Task<int> DeleteAsync(Guid roomId);
    }
}

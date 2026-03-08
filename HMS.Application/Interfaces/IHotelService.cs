using HMS.Application.DTOs.Hotels;

namespace HMS.Application.Interfaces
{
    public interface IHotelService
    {
        Task<(List<HotelDto> Hotels, int Total)> GetAllAsync(
            string country, string city, int? rating, int? page, int? size);
        Task<HotelDetailsDto> GetByIdAsync(Guid hotelId);
        Task<int> CreateAsync(CreateHotelDto dto);
        Task<int> UpdateAsync(UpdateHotelDto dto);
        Task<int> DeleteAsync(Guid hotelId);
    }
}
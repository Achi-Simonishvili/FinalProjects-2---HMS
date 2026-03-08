using HMS.Application.DTOs.Reservations;

namespace HMS.Application.Interfaces
{
    public interface IReservationService
    {
        Task<List<ReservationDto>> GetAllAsync(
            Guid? hotelId, int? guestId, Guid? roomId,
            DateTime? date, bool activeOnly);
        Task<ReservationDto> GetByIdAsync(Guid reservationId);
        Task<int> CreateAsync(CreateReservationDto dto, int guestId);
        Task<int> UpdateAsync(UpdateReservationDto dto);
        Task<int> DeleteAsync(Guid reservationId);
    }
}

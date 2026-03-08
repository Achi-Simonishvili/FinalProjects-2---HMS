using HMS.Application.Common.Exceptions;
using HMS.Application.DTOs.Reservations;
using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using MapsterMapper;

namespace HMS.Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepo;
        private readonly IReservationRoomRepository _rrRepo;
        private readonly IMapper _mapper;

        public ReservationService(IReservationRepository reservationRepo,
            IReservationRoomRepository rrRepo, IMapper mapper)
        {
            _reservationRepo = reservationRepo;
            _rrRepo = rrRepo;
            _mapper = mapper;
        }

        public async Task<List<ReservationDto>> GetAllAsync(
            Guid? hotelId, int? guestId, Guid? roomId,
            DateTime? date, bool activeOnly)
        {
            var (items, _) = await _reservationRepo.GetAllAsync(
                filter: r =>
                    (!hotelId.HasValue || r.ReservationRooms.Any(
                        rr => rr.Room.HotelId == hotelId)) &&
                    (!guestId.HasValue || r.GuestId == guestId) &&
                    (!roomId.HasValue || r.ReservationRooms.Any(
                        rr => rr.RoomId == roomId)) &&
                    (!date.HasValue || (r.CheckInDate <= date &&
                        r.CheckOutDate > date)) &&
                    (!activeOnly || r.CheckOutDate >= DateTime.UtcNow),
                includeProperties: "ReservationRooms",
                tracking: false);
            return _mapper.Map<List<ReservationDto>>(items);
        }

        public async Task<ReservationDto> GetByIdAsync(Guid reservationId)
        {
            var r = await _reservationRepo.GetAsync(
                r => r.Id == reservationId,
                includeProperties: "ReservationRooms",
                tracking: false);
            if (r == null)
                throw new NotFoundException($"Reservation {reservationId} not found.");
            return _mapper.Map<ReservationDto>(r);
        }

        public async Task<int> CreateAsync(CreateReservationDto dto, int guestId)
        {
            if (dto.CheckInDate.Date < DateTime.Today)
                throw new BadRequestException(
                    "CheckIn date must be today or in the future.");
            if (dto.CheckOutDate <= dto.CheckInDate)
                throw new BadRequestException(
                    "CheckOut date must be after CheckIn date.");
            if (dto.RoomIds == null || !dto.RoomIds.Any())
                throw new BadRequestException("At least one room must be selected.");

            foreach (var roomId in dto.RoomIds)
            {
                bool unavailable = await _rrRepo.ExistsAsync(rr =>
                    rr.RoomId == roomId &&
                    rr.Reservation.CheckInDate < dto.CheckOutDate &&
                    rr.Reservation.CheckOutDate > dto.CheckInDate);
                if (unavailable)
                    throw new BadRequestException(
                        $"Room {roomId} is not available for the selected dates.");
            }

            var reservation = new Reservation
            {
                Id = Guid.NewGuid(),
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                GuestId = guestId,
                ReservationRooms = dto.RoomIds.Select(id =>
                    new ReservationRoom { RoomId = id }).ToList()
            };
            await _reservationRepo.AddAsync(reservation);
            return await _reservationRepo.SaveAsync();
        }
        public async Task<int> UpdateAsync(UpdateReservationDto dto)
        {
            var reservation = await _reservationRepo.GetAsync(
                r => r.Id == dto.Id,
                includeProperties: "ReservationRooms");
            if (reservation == null)
                throw new NotFoundException($"Reservation {dto.Id} not found.");

            if (dto.CheckInDate.Date < DateTime.Today)
                throw new BadRequestException(
                    "CheckIn date must be today or in the future.");
            if (dto.CheckOutDate <= dto.CheckInDate)
                throw new BadRequestException(
                    "CheckOut date must be after CheckIn date.");

            foreach (var rr in reservation.ReservationRooms)
            {
                bool conflict = await _rrRepo.ExistsAsync(x =>
                    x.RoomId == rr.RoomId &&
                    x.ReservationId != dto.Id &&
                    x.Reservation.CheckInDate < dto.CheckOutDate &&
                    x.Reservation.CheckOutDate > dto.CheckInDate);
                if (conflict)
                    throw new BadRequestException(
                        $"Room {rr.RoomId} is not available for the new dates.");
            }

            reservation.CheckInDate = dto.CheckInDate;
            reservation.CheckOutDate = dto.CheckOutDate;
            return await _reservationRepo.SaveAsync();
        }

        public async Task<int> DeleteAsync(Guid reservationId)
        {
            var reservation = await _reservationRepo.GetAsync(r => r.Id == reservationId);
            if (reservation == null)
                throw new NotFoundException($"Reservation {reservationId} not found.");

            _reservationRepo.Remove(reservation);
            return await _reservationRepo.SaveAsync();
        }
    }
}

using HMS.Application.Common.Exceptions;
using HMS.Application.DTOs.Rooms;
using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using MapsterMapper;

namespace HMS.Application.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepo;
        private readonly IReservationRoomRepository _rrRepo;
        private readonly IMapper _mapper;

        public RoomService(IRoomRepository roomRepo,
            IReservationRoomRepository rrRepo, IMapper mapper)
        {
            _roomRepo = roomRepo;
            _rrRepo = rrRepo;
            _mapper = mapper;
        }

        public async Task<RoomDto> GetByIdAsync(Guid roomId)
        {
            var room = await _roomRepo.GetAsync(r => r.Id == roomId, tracking: false);
            if (room == null)
                throw new NotFoundException($"Room {roomId} not found.");
            return _mapper.Map<RoomDto>(room);
        }

        public async Task<List<RoomDto>> GetAvailableRoomsAsync(
            decimal? min, decimal? max, DateTime? date)
        {
            var (rooms, _) = await _roomRepo.GetAllAsync(
                filter: r => (!min.HasValue || r.Price >= min)
                          && (!max.HasValue || r.Price <= max),
                includeProperties: "ReservationRooms.Reservation",
                tracking: false);

            if (date.HasValue)
            {
                rooms = rooms.Where(r =>
                    !r.ReservationRooms.Any(rr =>
                        rr.Reservation.CheckInDate <= date.Value &&
                        rr.Reservation.CheckOutDate > date.Value)).ToList();
            }
            return _mapper.Map<List<RoomDto>>(rooms);
        }

        public async Task<int> CreateAsync(CreateRoomDto dto)
        {
            if (dto.Price <= 0)
                throw new BadRequestException("Room price must be greater than 0.");
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BadRequestException("Room name is required.");

            var entity = _mapper.Map<Room>(dto);
            entity.Id = Guid.NewGuid();
            await _roomRepo.AddAsync(entity);
            return await _roomRepo.SaveAsync();
        }

        public async Task<int> UpdateAsync(UpdateRoomDto dto)
        {
            var room = await _roomRepo.GetAsync(r => r.Id == dto.Id);
            if (room == null)
                throw new NotFoundException($"Room {dto.Id} not found.");
            if (dto.Price <= 0)
                throw new BadRequestException("Room price must be greater than 0.");

            room.Name = dto.Name;
            room.Price = dto.Price;
            return await _roomRepo.SaveAsync();
        }

        public async Task<int> DeleteAsync(Guid roomId)
        {
            var room = await _roomRepo.GetAsync(r => r.Id ==  roomId);
            if (room == null)
                throw new NotFoundException($"Room {roomId} not found.");

            bool hasActive = await _rrRepo.ExistsAsync (rr => rr.RoomId == roomId && rr.Reservation.CheckOutDate >= DateTime.UtcNow);

            if (hasActive)
                throw new BadRequestException("Cannot delete room with active or future reservations.");

            _roomRepo.Remove(room);
            return await _roomRepo.SaveAsync();
        }
    }
}

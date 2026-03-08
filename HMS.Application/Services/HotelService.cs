using HMS.Application.Common.Exceptions;
using HMS.Application.DTOs.Hotels;
using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using MapsterMapper;

namespace HMS.Application.Services
{
    public class HotelService : IHotelService
    {
        private readonly IHotelRepository _hotelRepo;
        private readonly IReservationRepository _reservationRepo;
        private readonly IMapper _mapper;

        public HotelService(IHotelRepository hotelRepo,
            IReservationRepository reservationRepo, IMapper mapper)
        {
            _hotelRepo = hotelRepo;
            _reservationRepo = reservationRepo;
            _mapper = mapper;
        }

        public async Task<(List<HotelDto>, int)> GetAllAsync(
            string country, string city, int? rating, int? page, int? size)
        {
            var (items, total) = await _hotelRepo.GetAllAsync(
                filter: h => (country == null || h.Country == country)
                          && (city == null || h.City == city)
                          && (!rating.HasValue || h.Rating == rating),
                pageNumber: page, pageSize: size,
                orderBy: "Name", ascending: true, tracking: false);
            return (_mapper.Map<List<HotelDto>>(items), total);
        }

        public async Task<HotelDetailsDto> GetByIdAsync(Guid hotelId)
        {
            var hotel = await _hotelRepo.GetAsync(
                h => h.Id == hotelId,
                includeProperties: "Rooms",
                tracking: false);
            if (hotel == null)
                throw new NotFoundException($"Hotel with id {hotelId} was not found.");
            return _mapper.Map<HotelDetailsDto>(hotel);
        }

        public async Task<int> CreateAsync(CreateHotelDto dto)
        {
            ValidateHotel(dto.Name, dto.Rating);
            var entity = _mapper.Map<Hotel>(dto);
            entity.Id = Guid.NewGuid();
            await _hotelRepo.AddAsync(entity);
            return await _hotelRepo.SaveAsync();
        }

        public async Task<int> UpdateAsync(UpdateHotelDto dto)
        {
            var hotel = await _hotelRepo.GetAsync(h => h.Id == dto.Id);
            if (hotel == null)
                throw new NotFoundException($"Hotel with id {dto.Id} was not found.");
            ValidateHotel(dto.Name, dto.Rating);
            _mapper.Map(dto, hotel);
            return await _hotelRepo.SaveAsync();
        }

        public async Task<int> DeleteAsync(Guid hotelId)
        {
            var hotel = await _hotelRepo.GetAsync(
                h => h.Id == hotelId, includeProperties: "Rooms");
            if (hotel == null)
                throw new NotFoundException($"Hotel with id {hotelId} was not found.");

            if (hotel.Rooms != null && hotel.Rooms.Any())
                throw new BadRequestException(
                    "Cannot delete hotel that still has rooms. Remove rooms first.");

            bool hasActiveReservations = await _reservationRepo.ExistsAsync(
                r => r.ReservationRooms.Any(rr => rr.Room.HotelId == hotelId)
                  && r.CheckOutDate >= DateTime.UtcNow);
            if (hasActiveReservations)
                throw new BadRequestException(
                    "Cannot delete hotel with active or future reservations.");

            _hotelRepo.Remove(hotel);
            return await _hotelRepo.SaveAsync();
        }

        private static void ValidateHotel(string name, int rating)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequestException("Hotel name is required.");
            if (rating < 1 || rating > 5)
                throw new BadRequestException("Rating must be between 1 and 5.");
        }

    }
}

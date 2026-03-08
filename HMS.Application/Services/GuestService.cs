using HMS.Application.Common.Exceptions;
using HMS.Application.DTOs.Guests;
using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using MapsterMapper;

namespace HMS.Application.Services
{
    public class GuestService : IGuestService
    {
        private readonly IGuestRepository _guestRepo;
        private readonly IReservationRepository _reservationRepo;
        private readonly IMapper _mapper;

        public GuestService(IGuestRepository guestRepo,
            IReservationRepository reservationRepo, IMapper mapper)
        {
            _guestRepo = guestRepo;
            _reservationRepo = reservationRepo;
            _mapper = mapper;
        }

        public async Task<GuestDto> GetByIdAsync(int guestId)
        {
            var guest = await _guestRepo.GetAsync(g => g.Id == guestId, tracking: false);
            if (guest == null)
                throw new NotFoundException($"Guest {guestId} not found.");
            return _mapper.Map<GuestDto>(guest);
        }

        public async Task<int> CreateAsync(CreateGuestDto dto)
        {
            if (await _guestRepo.ExistsAsync(g => g.PersonalNumber == dto.PersonalNumber))
                throw new BadRequestException(
                    $"A guest with personal number {dto.PersonalNumber} already exists.");
            if (await _guestRepo.ExistsAsync(g => g.PhoneNumber == dto.PhoneNumber))
                throw new BadRequestException(
                    $"A guest with phone number {dto.PhoneNumber} already exists.");

            var entity = _mapper.Map<Guest>(dto);
            await _guestRepo.AddAsync(entity);
            return await _guestRepo.SaveAsync();
        }

        public async Task<int> UpdateAsync(UpdateGuestDto dto)
        {
            var guest = await _guestRepo.GetAsync(g => g.Id == dto.Id);
            if (guest == null)
                throw new NotFoundException($"Guest {dto.Id} not found.");

            guest.FirstName = dto.FirstName;
            guest.LastName = dto.LastName;
            guest.PersonalNumber = dto.PersonalNumber;
            guest.PhoneNumber = dto.PhoneNumber;
            return await _guestRepo.SaveAsync();
        }

        public async Task<int> DeleteAsync(int guestId)
        {
            var guest = await _guestRepo.GetAsync(g => g.Id == guestId);
            if (guest == null)
                throw new NotFoundException($"Guest {guestId} not found.");

            bool hasActive = await _reservationRepo.ExistsAsync(
                r => r.GuestId == guestId &&
                     r.CheckOutDate >= DateTime.UtcNow);
            if (hasActive)
                throw new BadRequestException(
                    "Cannot delete guest with active or future reservations.");

            _guestRepo.Remove(guest);
            return await _guestRepo.SaveAsync();
        }
    }
}

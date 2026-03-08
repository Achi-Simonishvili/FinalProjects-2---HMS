using HMS.Application.Common.Exceptions;
using HMS.Application.DTOs.Managers;
using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using MapsterMapper;
using System.Security.Cryptography.X509Certificates;

namespace HMS.Application.Services
{
    public class ManagerService : IManagerService
    {
        private readonly IManagerRepository _managerRepo;
        private readonly IMapper _mapper;

        public ManagerService(IManagerRepository managerRepo, IMapper mapper)
        {
            _managerRepo = managerRepo;
            _mapper = mapper;
        }

        public async Task<List<ManagerDto>> GetByHotelAsync(Guid hotelId)
        {
            var (managers, _) = await _managerRepo.GetAllAsync(
                filter: m => m.HotelId == hotelId, 
                tracking: false
            );
            return _mapper.Map<List<ManagerDto>>(managers);
        }

        public async Task<int> CreateAsync(CreateManagerDto dto)
        {
            bool emailExists = await _managerRepo.ExistsAsync(m => m.Email == dto.Email);
            if (emailExists)
                throw new BadRequestException($"A manager with email {dto.Email} already exists.");
            
            bool personalNumberExists = await _managerRepo.ExistsAsync(m => m.PersonalNumber == dto.PersonalNumber);
            if (personalNumberExists)
                throw new BadRequestException($"A manager with personal number {dto.PersonalNumber} already exists.");

            var entity = _mapper.Map<Manager>(dto);
            await _managerRepo.AddAsync(entity);
            return await _managerRepo.SaveAsync();
        }

        public async Task<int> UpdateAsync(UpdateManagerDto dto)
        {
            var manager = await _managerRepo.GetAsync(m => m.Id == dto.Id);
            if (manager == null)
                throw new NotFoundException($"Manager with ID {dto.Id} not found.");

            manager.FirstName = dto.FirstName;
            manager.LastName = dto.LastName;
            manager.PhoneNumber = dto.PhoneNumber;
            return await _managerRepo.SaveAsync();
        }

        public async Task<int> DeleteAsync(int managerId)
        {
            var manager = await _managerRepo.GetAsync(m => m.Id == managerId);
            if (manager == null)
                throw new NotFoundException($"Manager with ID {managerId} not found.");

            var (_, count) = await _managerRepo.GetAllAsync(
                filter: m => m.HotelId == manager.HotelId);
            if (count <= 1)
                throw new BadRequestException(
                    "Cannot delete the last manager of a hotel.");

            _managerRepo.Remove(manager);
            return await _managerRepo.SaveAsync();
        }
    }
}

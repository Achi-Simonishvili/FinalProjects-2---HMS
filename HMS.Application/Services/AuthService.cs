using HMS.Application.Common.Exceptions;
using HMS.Application.DTOs.Auth;
using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;

namespace HMS.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IJwtTokenGenerator _jwtGenerator;
        private readonly IManagerRepository _managerRepo;
        private readonly IGuestRepository _guestRepo;
        private readonly IMapper _mapper;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IJwtTokenGenerator jwtGenerator,
            IManagerRepository managerRepo,
            IGuestRepository guestRepo,
            IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtGenerator = jwtGenerator;
            _managerRepo = managerRepo;
            _guestRepo = guestRepo;
            _mapper = mapper;
        }

        public async Task<string> RegisterGuestAsync(RegisterRequestDto dto)
        {
            var userId = await RegisterInternalAsync(dto, "Guest");

            var nameParts = dto.FullName.Split(' ');
            var guest = new Guest
            {
                FirstName = nameParts[0],
                LastName = nameParts.Length > 1 ? nameParts[1] : "",
                PersonalNumber = dto.PersonalNumber,
                PhoneNumber = dto.PhoneNumber
            };
            await _guestRepo.AddAsync(guest);
            await _guestRepo.SaveAsync();

            var user = await _userManager.FindByIdAsync(userId);
            user.GuestId = guest.Id;
            await _userManager.UpdateAsync(user);

            return userId;
        }

        public Task<string> RegisterAdminAsync(RegisterRequestDto dto)
            => RegisterInternalAsync(dto, "Admin");

        public async Task<string> RegisterManagerAsync(
            RegisterRequestDto dto, Guid hotelId)
        {
            var userId = await RegisterInternalAsync(dto, "Manager");

            var nameParts = dto.FullName.Split(' ');
            var manager = new Manager
            {
                FirstName = nameParts[0],
                LastName = nameParts.Length > 1 ? nameParts[1] : "",
                Email = dto.Email,
                PersonalNumber = dto.PersonalNumber,
                PhoneNumber = dto.PhoneNumber,
                HotelId = hotelId
            };
            await _managerRepo.AddAsync(manager);
            await _managerRepo.SaveAsync();

            var user = await _userManager.FindByIdAsync(userId);
            user.ManagerId = manager.Id;
            await _userManager.UpdateAsync(user);

            return userId;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userManager.FindByNameAsync(dto.UserName);
            if (user == null)
                throw new BadRequestException("Invalid username or password.");

            bool valid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!valid)
                throw new BadRequestException("Invalid username or password.");

            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtGenerator.GenerateToken(user, roles);
            return new LoginResponseDto(token);
        }

        private async Task<string> RegisterInternalAsync(
            RegisterRequestDto dto, string role)
        {
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                NormalizedUserName = dto.Email.ToUpper(),
                Email = dto.Email,
                NormalizedEmail = dto.Email.ToUpper(),
                FullName = dto.FullName
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                throw new BadRequestException(
                    string.Join(", ", result.Errors.Select(e => e.Description)));

            await EnsureRoleExistsAsync(role);
            await _userManager.AddToRoleAsync(user, role);
            return user.Id;
        }

        private async Task EnsureRoleExistsAsync(string role)
        {
            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

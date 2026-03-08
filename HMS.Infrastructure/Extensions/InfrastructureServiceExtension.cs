using HMS.Application.Interfaces;
using HMS.Infrastructure.Identity;
using HMS.Infrastructure.Mappings;
using HMS.Infrastructure.Persistence;
using HMS.Infrastructure.Repositories;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HMS.Infrastructure.Extensions
{
    public static class InfrastructureServiceExtension
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            // Database
            services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlServer(
                    config.GetConnectionString("DefaultConnection")));

            // Repositories
            services.AddScoped<IHotelRepository,
                HotelRepository>();
            services.AddScoped<IRoomRepository,
                RoomRepository>();
            services.AddScoped<IManagerRepository,
                ManagerRepository>();
            services.AddScoped<IGuestRepository,
                GuestRepository>();
            services.AddScoped<IReservationRepository,
                ReservationRepository>();
            services.AddScoped<IReservationRoomRepository,
                ReservationRoomRepository>();

            // JWT
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

            // Mapster
            var mapConfig = new TypeAdapterConfig();
            MappingConfig.RegisterMappings(mapConfig);
            services.AddSingleton(mapConfig);
            services.AddScoped<IMapper, ServiceMapper>();

            return services;
        }
    }
}

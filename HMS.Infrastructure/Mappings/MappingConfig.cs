using HMS.Application.DTOs.Auth;
using HMS.Application.DTOs.Guests;
using HMS.Application.DTOs.Hotels;
using HMS.Application.DTOs.Managers;
using HMS.Application.DTOs.Reservations;
using HMS.Application.DTOs.Rooms;
using HMS.Domain.Entities;
using Mapster;

namespace HMS.Infrastructure.Mappings
{
    public static class MappingConfig
    {
        public static void RegisterMappings(TypeAdapterConfig config)
        {
            // Hotel
            config.NewConfig<Hotel, HotelDto>();
            config.NewConfig<Hotel, HotelDetailsDto>()
                .Map(d => d.Rooms, s => s.Rooms);
            config.NewConfig<CreateHotelDto, Hotel>();
            config.NewConfig<UpdateHotelDto, Hotel>();

            // Room
            config.NewConfig<Room, RoomDto>();
            config.NewConfig<CreateRoomDto, Room>();

            // Manager
            config.NewConfig<Manager, ManagerDto>();
            config.NewConfig<CreateManagerDto, Manager>();

            // Guest
            config.NewConfig<Guest, GuestDto>();
            config.NewConfig<CreateGuestDto, Guest>();

            // Reservation
            config.NewConfig<Reservation, ReservationDto>()
                .Map(d => d.RoomIds,
                     s => s.ReservationRooms
                           .Select(rr => rr.RoomId).ToList());
        }
    }
}

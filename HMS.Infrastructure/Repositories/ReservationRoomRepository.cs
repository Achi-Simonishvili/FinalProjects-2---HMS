using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using HMS.Infrastructure.Persistence;

namespace HMS.Infrastructure.Repositories
{
    public class ReservationRoomRepository
        : RepositoryBase<ReservationRoom>, IReservationRoomRepository
    { 
        public ReservationRoomRepository(AppDbContext ctx) : base(ctx) { } 
    }

}

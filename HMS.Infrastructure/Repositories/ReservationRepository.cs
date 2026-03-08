using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using HMS.Infrastructure.Persistence;

namespace HMS.Infrastructure.Repositories
{
    public class ReservationRepository
        : RepositoryBase<Reservation>, IReservationRepository
    { 
        public ReservationRepository(AppDbContext ctx) : base(ctx) { } 
    }

}

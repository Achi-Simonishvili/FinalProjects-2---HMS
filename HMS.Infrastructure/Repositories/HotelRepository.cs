using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using HMS.Infrastructure.Persistence;

namespace HMS.Infrastructure.Repositories
{
    public class HotelRepository
        : RepositoryBase<Hotel>, IHotelRepository
    { 
        public HotelRepository(AppDbContext ctx) : base(ctx) { } 
    }
}

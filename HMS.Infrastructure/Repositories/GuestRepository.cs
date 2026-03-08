using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using HMS.Infrastructure.Persistence;

namespace HMS.Infrastructure.Repositories
{
    public class GuestRepository
    : RepositoryBase<Guest>, IGuestRepository
    {
        public GuestRepository(AppDbContext ctx) : base(ctx) { }
    }
}

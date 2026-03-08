using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using HMS.Infrastructure.Persistence;

namespace HMS.Infrastructure.Repositories
{
    public class RoomRepository
      : RepositoryBase<Room>, IRoomRepository
    { 
        public RoomRepository(AppDbContext ctx) : base(ctx) { } 
    }

}

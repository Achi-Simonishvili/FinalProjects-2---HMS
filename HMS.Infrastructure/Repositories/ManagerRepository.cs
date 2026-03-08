using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using HMS.Infrastructure.Persistence;

namespace HMS.Infrastructure.Repositories
{
    public class ManagerRepository
        : RepositoryBase<Manager>, IManagerRepository
    { 
        public ManagerRepository(AppDbContext ctx) : base(ctx) { } 
    }
}

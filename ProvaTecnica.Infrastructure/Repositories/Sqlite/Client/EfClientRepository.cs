using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;
using ProvaTecnica.Infrastructure.Persistence;

namespace ProvaTecnica.Infrastructure.Repositories.Sqlite.Client;

public class EfClientRepository : EfRepositoryBase<ClientEntity>, IClientRepository
{
    public EfClientRepository(AppDbContext db) : base(db)
    {
    }
}
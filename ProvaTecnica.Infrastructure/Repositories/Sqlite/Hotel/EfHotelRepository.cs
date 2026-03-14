using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;
using ProvaTecnica.Infrastructure.Persistence;

namespace ProvaTecnica.Infrastructure.Repositories.Sqlite.Hotel;

public class EfHotelRepository : EfRepositoryBase<HotelEntity>, IHotelRepository
{
    public EfHotelRepository(AppDbContext db) : base(db)
    {
    }
}
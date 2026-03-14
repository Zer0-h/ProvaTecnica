using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;
using ProvaTecnica.Infrastructure.Persistence;

namespace ProvaTecnica.Infrastructure.Repositories.Sqlite.HotelBooking;

public class EfHotelBookingRepository : EfRepositoryBase<HotelBookingEntity>, IHotelBookingRepository
{
    public EfHotelBookingRepository(AppDbContext db) : base(db)
    {
    }
}
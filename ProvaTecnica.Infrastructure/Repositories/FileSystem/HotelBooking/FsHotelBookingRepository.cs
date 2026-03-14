using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;

namespace ProvaTecnica.Infrastructure.Repositories.FileSystem.HotelBooking;

public class FsHotelBookingRepository : FileSystemRepositoryBase<HotelBookingEntity>, IHotelBookingRepository
{
    public FsHotelBookingRepository(string baseFolder) : base(baseFolder, "HotelBooking")
    {
    }

    protected override int GetId(HotelBookingEntity entity)
    {
        return entity.Id;
    }

    protected override void SetId(HotelBookingEntity entity, int id)
    {
        entity.Id = id;
    }
}
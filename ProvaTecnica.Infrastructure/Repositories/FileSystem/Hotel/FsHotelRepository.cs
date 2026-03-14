using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;

namespace ProvaTecnica.Infrastructure.Repositories.FileSystem.Hotel;

public class FsHotelRepository : FileSystemRepositoryBase<HotelEntity>, IHotelRepository
{
    public FsHotelRepository(string baseFolder) : base(baseFolder, "Hotel")
    {
    }

    protected override int GetId(HotelEntity entity)
    {
        return entity.Id;
    }

    protected override void SetId(HotelEntity entity, int id)
    {
        entity.Id = id;
    }
}
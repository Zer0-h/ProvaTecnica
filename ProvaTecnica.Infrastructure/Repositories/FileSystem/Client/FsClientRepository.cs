using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;

namespace ProvaTecnica.Infrastructure.Repositories.FileSystem.Client;

public class FsClientRepository : FileSystemRepositoryBase<ClientEntity>, IClientRepository
{
    public FsClientRepository(string baseFolder) : base(baseFolder, "Client")
    {
    }

    protected override int GetId(ClientEntity entity)
    {
        return entity.Id;
    }

    protected override void SetId(ClientEntity entity, int id)
    {
        entity.Id = id;
    }
}
using ProvaTecnica.Application.DTOs.Client;
using ProvaTecnica.Application.Interfaces.Client;
using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;

namespace ProvaTecnica.Application.Services.Client;

public class ClientService : IClientService
{
    private readonly IClientRepository _repo;

    public ClientService(IClientRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<ClientResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return (await _repo.GetAllAsync(ct)).Select(Map);
    }

    public async Task<ClientResponse> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var client = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Client {id} not found.");
        return Map(client);
    }

    public async Task<ClientResponse> CreateAsync(CreateClientRequest request, CancellationToken ct = default)
    {
        var client = ClientEntity.Create(request.Name, request.Address, request.Phone);
        return Map(await _repo.AddAsync(client, ct));
    }

    public async Task<ClientResponse> UpdateAsync(int id, UpdateClientRequest request, CancellationToken ct = default)
    {
        var client = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Client {id} not found.");
        client.Update(request.Name, request.Address, request.Phone);
        return Map(await _repo.UpdateAsync(client, ct));
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        _ = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Client {id} not found.");
        await _repo.DeleteAsync(id, ct);
    }

    private static ClientResponse Map(ClientEntity c)
    {
        return new(c.Id, c.Name, c.Address, c.Phone, c.CreatedDate);
    }
}
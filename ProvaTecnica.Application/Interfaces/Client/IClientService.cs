using ProvaTecnica.Application.DTOs.Client;

namespace ProvaTecnica.Application.Interfaces.Client;

public interface IClientService
{
    Task<IEnumerable<ClientResponse>> GetAllAsync(CancellationToken ct = default);

    Task<ClientResponse> GetByIdAsync(int id, CancellationToken ct = default);

    Task<ClientResponse> CreateAsync(CreateClientRequest request, CancellationToken ct = default);

    Task<ClientResponse> UpdateAsync(int id, UpdateClientRequest request, CancellationToken ct = default);

    Task DeleteAsync(int id, CancellationToken ct = default);
}
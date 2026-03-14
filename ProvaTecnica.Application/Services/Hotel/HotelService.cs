using ProvaTecnica.Application.DTOs.Hotel;
using ProvaTecnica.Application.Interfaces.Hotel;
using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;

namespace ProvaTecnica.Application.Services.Hotel;

public class HotelService : IHotelService
{
    private readonly IHotelRepository _repo;

    public HotelService(IHotelRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<HotelResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return (await _repo.GetAllAsync(ct)).Select(Map);
    }

    public async Task<HotelResponse> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var hotel = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Hotel {id} not found.");
        return Map(hotel);
    }

    public async Task<HotelResponse> CreateAsync(CreateHotelRequest request, CancellationToken ct = default)
    {
        var hotel = HotelEntity.Create(request.Name, request.Address);
        return Map(await _repo.AddAsync(hotel, ct));
    }

    public async Task<HotelResponse> UpdateAsync(int id, UpdateHotelRequest request, CancellationToken ct = default)
    {
        var hotel = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Hotel {id} not found.");
        hotel.Update(request.Name, request.Address);
        return Map(await _repo.UpdateAsync(hotel, ct));
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        _ = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Hotel {id} not found.");
        await _repo.DeleteAsync(id, ct);
    }

    private static HotelResponse Map(HotelEntity h)
    {
        return new(h.Id, h.Name, h.Address, h.CreatedDate);
    }
}
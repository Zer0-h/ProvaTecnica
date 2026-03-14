using ProvaTecnica.Application.DTOs.Hotel;

namespace ProvaTecnica.Application.Interfaces.Hotel;

public interface IHotelService
{
    Task<IEnumerable<HotelResponse>> GetAllAsync(CancellationToken ct = default);

    Task<HotelResponse> GetByIdAsync(int id, CancellationToken ct = default);

    Task<HotelResponse> CreateAsync(CreateHotelRequest request, CancellationToken ct = default);

    Task<HotelResponse> UpdateAsync(int id, UpdateHotelRequest request, CancellationToken ct = default);

    Task DeleteAsync(int id, CancellationToken ct = default);
}
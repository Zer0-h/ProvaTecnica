using ProvaTecnica.Application.DTOs.HotelBooking;

namespace ProvaTecnica.Application.Interfaces.HotelBooking;

public interface IHotelBookingService
{
    Task<IEnumerable<HotelBookingResponse>> GetAllAsync(CancellationToken ct = default);

    Task<HotelBookingResponse> GetByIdAsync(int id, CancellationToken ct = default);

    Task<HotelBookingResponse> CreateAsync(CreateHotelBookingRequest request, CancellationToken ct = default);

    Task<HotelBookingResponse> UpdateAsync(int id, UpdateHotelBookingRequest request, CancellationToken ct = default);

    Task DeleteAsync(int id, CancellationToken ct = default);
}
using ProvaTecnica.Application.DTOs.HotelBooking;
using ProvaTecnica.Application.Interfaces.HotelBooking;
using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;

namespace ProvaTecnica.Application.Services.HotelBooking;

public class HotelBookingService : IHotelBookingService
{
    private readonly IHotelBookingRepository _repo;
    private readonly IHotelRepository _hotelRepo;
    private readonly IClientRepository _clientRepo;

    public HotelBookingService(
        IHotelBookingRepository repo,
        IHotelRepository hotelRepo,
        IClientRepository clientRepo)
    {
        _repo = repo;
        _hotelRepo = hotelRepo;
        _clientRepo = clientRepo;
    }

    public async Task<IEnumerable<HotelBookingResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return (await _repo.GetAllAsync(ct)).Select(Map);
    }

    public async Task<HotelBookingResponse> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var booking = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"HotelBooking {id} not found.");
        return Map(booking);
    }

    public async Task<HotelBookingResponse> CreateAsync(CreateHotelBookingRequest request, CancellationToken ct = default)
    {
        _ = await _hotelRepo.GetByIdAsync(request.HotelId, ct)
            ?? throw new ArgumentException($"Hotel {request.HotelId} does not exist.");
        _ = await _clientRepo.GetByIdAsync(request.ClientId, ct)
            ?? throw new ArgumentException($"Client {request.ClientId} does not exist.");

        var booking = HotelBookingEntity.Create(request.HotelId, request.Name, request.Address, request.ClientId);
        return Map(await _repo.AddAsync(booking, ct));
    }

    public async Task<HotelBookingResponse> UpdateAsync(int id, UpdateHotelBookingRequest request, CancellationToken ct = default)
    {
        var booking = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"HotelBooking {id} not found.");

        _ = await _hotelRepo.GetByIdAsync(request.HotelId, ct)
            ?? throw new ArgumentException($"Hotel {request.HotelId} does not exist.");
        _ = await _clientRepo.GetByIdAsync(request.ClientId, ct)
            ?? throw new ArgumentException($"Client {request.ClientId} does not exist.");

        booking.Update(request.HotelId, request.Name, request.Address, request.ClientId);
        return Map(await _repo.UpdateAsync(booking, ct));
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        _ = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"HotelBooking {id} not found.");
        await _repo.DeleteAsync(id, ct);
    }

    private static HotelBookingResponse Map(HotelBookingEntity b)
    {
        return new(b.Id, b.HotelId, b.Name, b.Address, b.CreatedDate, b.ClientId);
    }
}
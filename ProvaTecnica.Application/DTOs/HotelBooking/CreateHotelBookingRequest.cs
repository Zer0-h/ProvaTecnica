namespace ProvaTecnica.Application.DTOs.HotelBooking;

public record CreateHotelBookingRequest(int HotelId, string Name, string Address, int ClientId);
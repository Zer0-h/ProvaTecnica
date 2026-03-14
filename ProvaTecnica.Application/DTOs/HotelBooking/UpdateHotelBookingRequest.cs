namespace ProvaTecnica.Application.DTOs.HotelBooking;

public record UpdateHotelBookingRequest(int HotelId, string Name, string Address, int ClientId);
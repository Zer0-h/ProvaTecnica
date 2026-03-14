namespace ProvaTecnica.Application.DTOs.HotelBooking;

public record HotelBookingResponse(int Id, int HotelId, string Name, string Address, DateTime CreatedDate, int ClientId);
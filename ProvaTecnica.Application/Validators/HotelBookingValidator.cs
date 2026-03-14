namespace ProvaTecnica.Application.Validators;

public static class HotelBookingValidator
{
    public static IEnumerable<string> Validate(int hotelId, string name, string address, int clientId)
    {
        if (hotelId <= 0) yield return "HotelId must be a positive integer.";
        if (clientId <= 0) yield return "ClientId must be a positive integer.";
        if (string.IsNullOrWhiteSpace(name)) yield return "Name is required.";
        if (string.IsNullOrWhiteSpace(address)) yield return "Address is required.";
    }
}
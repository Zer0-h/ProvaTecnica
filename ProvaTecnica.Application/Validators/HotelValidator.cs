namespace ProvaTecnica.Application.Validators;

public static class HotelValidator
{
    public static IEnumerable<string> Validate(string name, string address)
    {
        if (string.IsNullOrWhiteSpace(name)) yield return "Name is required.";
        else if (name.Length > 200) yield return "Name must not exceed 200 characters.";

        if (string.IsNullOrWhiteSpace(address)) yield return "Address is required.";
        else if (address.Length > 500) yield return "Address must not exceed 500 characters.";
    }
}
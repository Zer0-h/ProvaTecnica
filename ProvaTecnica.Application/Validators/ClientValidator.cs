namespace ProvaTecnica.Application.Validators;

public static class ClientValidator
{
    public static IEnumerable<string> Validate(string name, string address, string phone)
    {
        if (string.IsNullOrWhiteSpace(name)) yield return "Name is required.";
        else if (name.Length > 200) yield return "Name must not exceed 200 characters.";

        if (string.IsNullOrWhiteSpace(address)) yield return "Address is required.";

        if (string.IsNullOrWhiteSpace(phone)) yield return "Phone is required.";
        else if (phone.Length > 50) yield return "Phone must not exceed 50 characters.";
    }
}
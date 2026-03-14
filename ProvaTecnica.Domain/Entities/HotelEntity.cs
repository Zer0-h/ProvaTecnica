namespace ProvaTecnica.Domain.Entities;

public class HotelEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }

    public static HotelEntity Create(string name, string address)
    {
        return new()
        {
            Name = name,
            Address = address,
            CreatedDate = DateTime.UtcNow
        };
    }

    public void Update(string name, string address)
    {
        Name = name;
        Address = address;
    }
}
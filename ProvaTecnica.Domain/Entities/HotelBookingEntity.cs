namespace ProvaTecnica.Domain.Entities;

public class HotelBookingEntity
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public int ClientId { get; set; }

    public static HotelBookingEntity Create(int hotelId, string name, string address, int clientId)
    {
        return new()
        {
            HotelId = hotelId,
            Name = name,
            Address = address,
            ClientId = clientId,
            CreatedDate = DateTime.UtcNow
        };
    }

    public void Update(int hotelId, string name, string address, int clientId)
    {
        HotelId = hotelId;
        Name = name;
        Address = address;
        ClientId = clientId;
    }
}
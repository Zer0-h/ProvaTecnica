namespace ProvaTecnica.Domain.Entities;

public class ClientEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }

    public static ClientEntity Create(string name, string address, string phone)
    {
        return new()
        {
            Name = name,
            Address = address,
            Phone = phone,
            CreatedDate = DateTime.UtcNow
        };
    }

    public void Update(string name, string address, string phone)
    {
        Name = name;
        Address = address;
        Phone = phone;
    }
}
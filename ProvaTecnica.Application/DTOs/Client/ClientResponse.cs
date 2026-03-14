namespace ProvaTecnica.Application.DTOs.Client;

public record ClientResponse(int Id, string Name, string Address, string Phone, DateTime CreatedDate);
using ProvaTecnica.Application.Interfaces.Client;
using ProvaTecnica.Application.Interfaces.Hotel;
using ProvaTecnica.Application.Interfaces.HotelBooking;
using ProvaTecnica.Application.Services.Client;
using ProvaTecnica.Application.Services.Hotel;
using ProvaTecnica.Application.Services.HotelBooking;

namespace ProvaTecnica.Api.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IHotelService, HotelService>();
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IHotelBookingService, HotelBookingService>();
        return services;
    }
}
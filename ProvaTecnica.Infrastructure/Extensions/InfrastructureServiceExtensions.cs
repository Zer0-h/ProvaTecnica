using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProvaTecnica.Domain.Configuration;
using ProvaTecnica.Domain.Interfaces;
using ProvaTecnica.Infrastructure.Persistence;
using ProvaTecnica.Infrastructure.Repositories.FileSystem.Client;
using ProvaTecnica.Infrastructure.Repositories.FileSystem.Hotel;
using ProvaTecnica.Infrastructure.Repositories.FileSystem.HotelBooking;
using ProvaTecnica.Infrastructure.Repositories.Sqlite.Client;
using ProvaTecnica.Infrastructure.Repositories.Sqlite.Hotel;
using ProvaTecnica.Infrastructure.Repositories.Sqlite.HotelBooking;

namespace ProvaTecnica.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, AppSettings settings)
    {
        switch (settings.DataType)
        {
            case DataType.FS:
                RegisterFileSystemRepositories(services, settings.FsFolder);
                break;

            case DataType.DB:
                RegisterSqliteRepositories(services);
                break;

            default:
                throw new InvalidOperationException($"Unknown DATA_TYPE: {settings.DataType}");
        }

        return services;
    }

    private static void RegisterFileSystemRepositories(IServiceCollection services, string baseFolder)
    {
        services.AddSingleton<IHotelRepository>(_ => new FsHotelRepository(baseFolder));
        services.AddSingleton<IClientRepository>(_ => new FsClientRepository(baseFolder));
        services.AddSingleton<IHotelBookingRepository>(_ => new FsHotelBookingRepository(baseFolder));
    }

    private static void RegisterSqliteRepositories(IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseSqlite("Data Source=provaTecnica.db"));

        using var sp = services.BuildServiceProvider();
        sp.GetRequiredService<AppDbContext>().Database.EnsureCreated();

        services.AddScoped<IHotelRepository, EfHotelRepository>();
        services.AddScoped<IClientRepository, EfClientRepository>();
        services.AddScoped<IHotelBookingRepository, EfHotelBookingRepository>();
    }
}
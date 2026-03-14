using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using ProvaTecnica.Domain.Configuration;
using ProvaTecnica.Domain.Interfaces;
using ProvaTecnica.Infrastructure.Repositories.FileSystem.Client;
using ProvaTecnica.Infrastructure.Repositories.FileSystem.Hotel;
using ProvaTecnica.Infrastructure.Repositories.FileSystem.HotelBooking;

namespace ProvaTecnica.IntegrationTests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>, IDisposable
{
    private readonly string _tempFolder =
        Path.Combine(Path.GetTempPath(), $"integration_{Guid.NewGuid()}");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            RemoveRegistration<IHotelRepository>(services);
            RemoveRegistration<IClientRepository>(services);
            RemoveRegistration<IHotelBookingRepository>(services);
            RemoveRegistration<AppSettings>(services);

            var settings = new AppSettings { DataType = DataType.FS, FsFolder = _tempFolder };
            services.AddSingleton(settings);
            services.AddSingleton<IHotelRepository>(_ => new FsHotelRepository(_tempFolder));
            services.AddSingleton<IClientRepository>(_ => new FsClientRepository(_tempFolder));
            services.AddSingleton<IHotelBookingRepository>(_ => new FsHotelBookingRepository(_tempFolder));
        });
    }

    public new void Dispose()
    {
        base.Dispose();
        if (Directory.Exists(_tempFolder))
            Directory.Delete(_tempFolder, recursive: true);
    }

    private static void RemoveRegistration<T>(IServiceCollection services)
    {
        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(T));
        if (descriptor is not null) services.Remove(descriptor);
    }
}
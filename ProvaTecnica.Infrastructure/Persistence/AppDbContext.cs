using Microsoft.EntityFrameworkCore;
using ProvaTecnica.Domain.Entities;

namespace ProvaTecnica.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<HotelEntity> Hotels => Set<HotelEntity>();
    public DbSet<ClientEntity> Clients => Set<ClientEntity>();
    public DbSet<HotelBookingEntity> HotelBookings => Set<HotelBookingEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HotelEntity>(e =>
        {
            e.ToTable("Hotel", "hot");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.Property(x => x.Address).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<ClientEntity>(e =>
        {
            e.ToTable("Client", "cus");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.Property(x => x.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<HotelBookingEntity>(e =>
        {
            e.ToTable("HotelBooking", "hot");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.HasOne<HotelEntity>().WithMany().HasForeignKey(x => x.HotelId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ClientEntity>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
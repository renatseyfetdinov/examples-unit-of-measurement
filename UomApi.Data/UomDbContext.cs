using Microsoft.EntityFrameworkCore;
using UomApi.Data.Entities;

namespace UomApi.Data;

public class UomDbContext : DbContext
{
    public UomDbContext(DbContextOptions<UomDbContext> options)
        : base(options)
    {
    }

    public DbSet<UnitOfMeasurement> UnitOfMeasurements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UnitOfMeasurement>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();
        });
    }
}


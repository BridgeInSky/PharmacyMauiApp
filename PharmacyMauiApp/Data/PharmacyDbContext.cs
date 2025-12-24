using Microsoft.EntityFrameworkCore;
using PharmacyMauiApp.Models;

namespace PharmacyMauiApp.Data;

public class PharmacyDbContext : DbContext
{
    public DbSet<Manufacturer> Manufacturers { get; set; }
    public DbSet<Medicine> Medicines { get; set; }
    public DbSet<Sale> Sales { get; set; }

    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options)
        : base(options)
    {
        Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Medicine>()
            .HasOne(m => m.Manufacturer)
            .WithMany(mf => mf.Medicines)
            .HasForeignKey(m => m.ManufacturerId);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Medicine)
            .WithMany(m => m.Sales)
            .HasForeignKey(s => s.MedicineId);
    }
}
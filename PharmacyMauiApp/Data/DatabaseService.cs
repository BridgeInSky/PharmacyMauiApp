using Microsoft.EntityFrameworkCore;
using PharmacyMauiApp.Models;

namespace PharmacyMauiApp.Data;

public class DatabaseService(PharmacyDbContext context)  // Первичный конструктор
{
    private readonly PharmacyDbContext _context = context;

    // CRUD для Manufacturer
    public async Task<List<Manufacturer>> GetManufacturersAsync() =>
        await _context.Manufacturers.ToListAsync();

    public async Task<Manufacturer> GetManufacturerAsync(int id) =>
        await _context.Manufacturers.FindAsync(id);

    public async Task AddManufacturerAsync(Manufacturer manufacturer)
    {
        await _context.Manufacturers.AddAsync(manufacturer);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateManufacturerAsync(Manufacturer manufacturer)
    {
        _context.Manufacturers.Update(manufacturer);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteManufacturerAsync(Manufacturer manufacturer)
    {
        _context.Manufacturers.Remove(manufacturer);
        await _context.SaveChangesAsync();
    }

    // CRUD для Medicine
    public async Task<List<Medicine>> GetMedicinesAsync() =>
        await _context.Medicines.Include(m => m.Manufacturer).ToListAsync();

    public async Task<Medicine> GetMedicineAsync(int id) =>
        await _context.Medicines.Include(m => m.Manufacturer).FirstOrDefaultAsync(m => m.Id == id);

    public async Task AddMedicineAsync(Medicine medicine)
    {
        await _context.Medicines.AddAsync(medicine);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateMedicineAsync(Medicine medicine)
    {
        _context.Medicines.Update(medicine);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteMedicineAsync(Medicine medicine)
    {
        _context.Medicines.Remove(medicine);
        await _context.SaveChangesAsync();
    }

    // CRUD для Sale
    public async Task<List<Sale>> GetSalesAsync() =>
        await _context.Sales.Include(s => s.Medicine).ToListAsync();

    public async Task<Sale> GetSaleAsync(int id) =>
        await _context.Sales.Include(s => s.Medicine).FirstOrDefaultAsync(s => s.Id == id);

    public async Task AddSaleAsync(Sale sale)
    {
        await _context.Sales.AddAsync(sale);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateSaleAsync(Sale sale)
    {
        _context.Sales.Update(sale);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSaleAsync(Sale sale)
    {
        _context.Sales.Remove(sale);
        await _context.SaveChangesAsync();
    }
}
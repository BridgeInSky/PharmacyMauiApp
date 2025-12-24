namespace PharmacyMauiApp.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime SaleDate { get; set; }
    public int QuantitySold { get; set; }
    public decimal TotalPrice { get; set; }

    public int MedicineId { get; set; }
    public Medicine Medicine { get; set; }
}
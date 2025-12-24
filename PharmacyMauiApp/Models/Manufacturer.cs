namespace PharmacyMauiApp.Models;

public class Manufacturer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Country { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }

    public List<Medicine> Medicines { get; set; } = new();
}
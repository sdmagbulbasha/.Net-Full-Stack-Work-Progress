
namespace VehicleRentalSystem.Models;

public class RentalConfiguration
{
    public string CompanyName { get; private set; }

    public decimal GSTRate { get; private set; }

    public int MaximumRentalDays { get; private set; }

    private RentalConfiguration()
    {
        CompanyName = "ABC Vehicle Rentals";
        GSTRate = 18;
        MaximumRentalDays = 30;
    }

    public static RentalConfiguration CreateConfiguration()
    {
        return new RentalConfiguration();
    }

    public void DisplayConfiguration()
    {
        Console.WriteLine("\n===== RENTAL CONFIGURATION =====");
        Console.WriteLine("Company Name: " + CompanyName);
        Console.WriteLine("GST Rate: " + GSTRate + "%");
        Console.WriteLine("Maximum Rental Days: " + MaximumRentalDays);
    }
}

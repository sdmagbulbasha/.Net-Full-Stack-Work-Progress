
namespace VehicleRentalSystem.Models;

public class Bike : Vehicle
{
    public int EngineCapacity { get; set; }
    public bool HelmetAvailable { get; set; }
    public decimal Mileage { get; set; }

    public Bike(
        int vehicleId,
        string vehicleName,
        decimal rentalPricePerDay,
        string registrationNumber,
        string vehicleColor,
        int engineCapacity,
        bool helmetAvailable,
        decimal mileage)
        : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        RegistrationNumber = registrationNumber;
        VehicleColor = vehicleColor;
        EngineCapacity = engineCapacity;
        HelmetAvailable = helmetAvailable;
        Mileage = mileage;
    }

    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);
        decimal helmetCharge = 100m;

        return baseAmount + helmetCharge;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();

        Console.WriteLine("Vehicle Type: Bike");
        Console.WriteLine("Engine Capacity: " + EngineCapacity + " CC");
        Console.WriteLine("Helmet Available: " +
            (HelmetAvailable ? "Yes" : "No"));
        Console.WriteLine("Mileage: " + Mileage + " KM/L");
        Console.WriteLine("Helmet Charge: Rs. 100");
    }
}

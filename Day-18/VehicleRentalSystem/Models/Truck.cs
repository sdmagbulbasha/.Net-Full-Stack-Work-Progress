
namespace VehicleRentalSystem.Models;

public class Truck : Vehicle
{
    public decimal LoadingCapacity { get; set; }
    public int NumberOfWheels { get; set; }
    public decimal MaximumLoad { get; set; }

    public Truck(
        int vehicleId,
        string vehicleName,
        decimal rentalPricePerDay,
        string registrationNumber,
        string vehicleColor,
        decimal loadingCapacity,
        int numberOfWheels,
        decimal maximumLoad)
        : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        RegistrationNumber = registrationNumber;
        VehicleColor = vehicleColor;
        LoadingCapacity = loadingCapacity;
        NumberOfWheels = numberOfWheels;
        MaximumLoad = maximumLoad;
    }

    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);
        decimal loadingCharge = 1000m;

        return baseAmount + loadingCharge;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();

        Console.WriteLine("Vehicle Type: Truck");
        Console.WriteLine("Loading Capacity: " + LoadingCapacity + " Tons");
        Console.WriteLine("Number of Wheels: " + NumberOfWheels);
        Console.WriteLine("Maximum Load: " + MaximumLoad + " Tons");
        Console.WriteLine("Loading Charge: Rs. 1000");
    }
}

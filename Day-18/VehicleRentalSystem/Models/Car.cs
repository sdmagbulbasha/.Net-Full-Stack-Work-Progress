
using VehicleRentalSystem.Models;

namespace VehicleRentalSystem.Models;

public class Car : Vehicle
{
    public int NumberOfSeats { get; set; }
    public string FuelType { get; set; }
    public bool IsACAvailable { get; set; }

    public Car(
        int vehicleId,
        string vehicleName,
        decimal rentalPricePerDay,
        string registrationNumber,
        string vehicleColor,
        int numberOfSeats,
        string fuelType,
        bool isACAvailable)
        : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        RegistrationNumber = registrationNumber;
        VehicleColor = vehicleColor;
        NumberOfSeats = numberOfSeats;
        FuelType = fuelType;
        IsACAvailable = isACAvailable;
    }

    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);
        decimal insuranceCharge = 500m;

        return baseAmount + insuranceCharge;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();

        Console.WriteLine("Vehicle Type: Car");
        Console.WriteLine("Number of Seats: " + NumberOfSeats);
        Console.WriteLine("Fuel Type: " + FuelType);
        Console.WriteLine("AC Available: " +
            (IsACAvailable ? "Yes" : "No"));
        Console.WriteLine("Insurance Charge: Rs. 500");
    }
}

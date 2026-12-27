
namespace VehicleRentalSystem.Models;

public class Vehicle
{
    private int vehicleId;
    private string vehicleName = string.Empty;
    private string registrationNumber = string.Empty;
    private decimal rentalPricePerDay;
    private bool isAvailable;

    public static string companyName = string.Empty;
    public static int totalVehicles;
    public static int totalBookings;
    public static decimal totalRevenue;

    private static int nextVehicleId = 100;

    public const decimal GST_RATE = 18;
    public const int MAX_RENTAL_DAYS = 30;

    public readonly DateTime registrationDate;

    public int VehicleId
    {
        get { return vehicleId; }
    }

    public decimal RentalPricePerDay
    {
        get { return rentalPricePerDay; }
        set
        {
            if (value > 0)
                rentalPricePerDay = value;
            else
                Console.WriteLine("Invalid rental price!");
        }
    }

    public string VehicleName { get; set; }
    public string VehicleColor { get; set; }

    public string RegistrationNumber
    {
        get { return registrationNumber; }
        init { registrationNumber = value; }
    }

    public bool IsAvailable
    {
        get { return isAvailable; }
        protected set { isAvailable = value; }
    }

    public int RentalDays { get; set; } = 1;

    public decimal TotalRentalAmount =>
        RentalPricePerDay * RentalDays;

    public decimal GSTAmount =>
        TotalRentalAmount * GST_RATE / 100;

    static Vehicle()
    {
        companyName = "ABC Vehicle Rentals";
        totalVehicles = 0;
        totalBookings = 0;
        totalRevenue = 0;

        Console.WriteLine("Vehicle class static constructor executed.");
    }

    public Vehicle() : this(0, "Default Vehicle", 1000m)
    {
        Console.WriteLine("Parameterless constructor executed.");
    }

    public Vehicle(int vehicleId, string vehicleName)
        : this(vehicleId, vehicleName, 1000m)
    {
        Console.WriteLine("Two-parameter constructor executed.");
    }

    public Vehicle(int vehicleId, string vehicleName, decimal rentalPricePerDay)
    {
        this.vehicleId = vehicleId;
        this.vehicleName = vehicleName;
        this.rentalPricePerDay = 1000m;

        VehicleName = vehicleName;
        VehicleColor = "Not Specified";

        RentalPricePerDay = rentalPricePerDay;

        isAvailable = true;
        registrationDate = DateTime.Now;

        if (vehicleId >= nextVehicleId)
            nextVehicleId = vehicleId + 1;

        totalVehicles++;

        Console.WriteLine("Three-parameter constructor executed.");
    }

    public Vehicle(Vehicle existingVehicle)
        : this(
            GetNextVehicleId(),
            existingVehicle.VehicleName,
            existingVehicle.RentalPricePerDay)
    {
        VehicleColor = existingVehicle.VehicleColor;
        isAvailable = true;

        Console.WriteLine("Copy constructor executed.");
    }

    private static int GetNextVehicleId()
    {
        return nextVehicleId++;
    }

    public static void DisplayCompanyDetails()
    {
        Console.WriteLine("\n===== COMPANY DETAILS =====");
        Console.WriteLine("Company Name: " + companyName);
        Console.WriteLine("GST Rate: " + GST_RATE + "%");
        Console.WriteLine("Maximum Rental Days: " + MAX_RENTAL_DAYS);
    }

    public static void DisplayStatistics()
    {
        Console.WriteLine("\n===== COMPANY STATISTICS =====");
        Console.WriteLine("Total Vehicles: " + totalVehicles);
        Console.WriteLine("Total Bookings: " + totalBookings);
        Console.WriteLine("Total Revenue: Rs. " + totalRevenue);
    }

    public static decimal CalculateGST(decimal amount)
    {
        return amount * GST_RATE / 100;
    }

    public static bool ValidateRentalDays(int days)
    {
        return days >= 1 && days <= MAX_RENTAL_DAYS;
    }

    public virtual void DisplayVehicleDetails()
    {
        Console.WriteLine("\n===== VEHICLE DETAILS =====");
        Console.WriteLine("Vehicle ID: " + VehicleId);
        Console.WriteLine("Vehicle Name: " + VehicleName);
        Console.WriteLine("Registration Number: " + RegistrationNumber);
        Console.WriteLine("Rental Price/Day: Rs. " + RentalPricePerDay);
        Console.WriteLine("Vehicle Color: " + VehicleColor);
        Console.WriteLine("Registration Date: " + registrationDate);
        Console.WriteLine("Availability: " +
            (isAvailable ? "Available" : "Rented"));
    }

    public void RentVehicle()
    {
        if (isAvailable)
        {
            isAvailable = false;
            Console.WriteLine(VehicleName + " rented successfully!");
        }
        else
        {
            Console.WriteLine(VehicleName + " is already rented.");
        }
    }

    public void ReturnVehicle()
    {
        if (!isAvailable)
        {
            isAvailable = true;
            Console.WriteLine(VehicleName + " returned successfully!");
        }
        else
        {
            Console.WriteLine(VehicleName + " is already available.");
        }
    }

    public virtual decimal CalculateRental(int days)
    {
        return RentalPricePerDay * days;
    }

    public void UpdateRentalPrice(decimal price)
    {
        RentalPricePerDay = price;
        Console.WriteLine("Rental price update operation completed.");
    }

    public static void CalculateRentalBill(
        decimal rentalPricePerDay,
        int rentalDays,
        out decimal baseRentalAmount,
        out decimal gstAmount,
        out decimal finalRentalAmount)
    {
        baseRentalAmount = rentalPricePerDay * rentalDays;
        gstAmount = CalculateGST(baseRentalAmount);
        finalRentalAmount = baseRentalAmount + gstAmount;
    }

    public static void DisplayRentalPrice(in decimal price)
    {
        Console.WriteLine("Rental Price Per Day: Rs. " + price);
    }

    public static decimal CalculateTotalAdditionalCharges(
        params decimal[] charges)
    {
        decimal total = 0;

        foreach (decimal charge in charges)
            total += charge;

        return total;
    }

    public void DisplayCurrentVehicle()
    {
        this.DisplayVehicleDetails();
    }
}

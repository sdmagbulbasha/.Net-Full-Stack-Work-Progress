
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem;

public class Program
{
    private static readonly RentalService rentalService = new();

    public static void Main(string[] args)
    {
        Vehicle.DisplayCompanyDetails();

        SeedVehicles();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== VEHICLE RENTAL SYSTEM ==========");
            Console.WriteLine("1. Add Vehicle");
            Console.WriteLine("2. Display All Vehicles");
            Console.WriteLine("3. Display Available Vehicles");
            Console.WriteLine("4. Register Customer");
            Console.WriteLine("5. Search Vehicle");
            Console.WriteLine("6. Book Vehicle");
            Console.WriteLine("7. Return Vehicle");
            Console.WriteLine("8. Calculate Rental Bill");
            Console.WriteLine("9. Display Booking History");
            Console.WriteLine("10. Display Company Statistics");
            Console.WriteLine("11. Display Configuration");
            Console.WriteLine("12. Demonstrate C# Concepts");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    AddVehicle();
                    break;

                case "2":
                    rentalService.DisplayAllVehicles();
                    break;

                case "3":
                    rentalService.DisplayAvailableVehicles();
                    break;

                case "4":
                    RegisterCustomer();
                    break;

                case "5":
                    SearchVehicle();
                    break;

                case "6":
                    BookVehicle();
                    break;

                case "7":
                    ReturnVehicle();
                    break;

                case "8":
                    CalculateRentalBill();
                    break;

                case "9":
                    rentalService.DisplayBookingHistory();
                    break;

                case "10":
                    rentalService.DisplayCompanyStatistics();
                    break;

                case "11":
                    RentalConfiguration configuration =
                        RentalConfiguration.CreateConfiguration();

                    configuration.DisplayConfiguration();
                    break;

                case "12":
                    DemonstrateConcepts();
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Thank you for using ABC Vehicle Rentals!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }

    private static void SeedVehicles()
    {
        rentalService.AddVehicle(
            new Car(101, "Swift", 1500m, "AP39AB1234",
                "White", 5, "Petrol", true));

        rentalService.AddVehicle(
            new Bike(102, "Royal Enfield", 800m, "AP39CD5678",
                "Black", 350, true, 35m));

        rentalService.AddVehicle(
            new Truck(103, "Tata Truck", 3000m, "AP39EF9012",
                "Blue", 10m, 10, 15m));

        rentalService.AddVehicle(
            new Car(104, "Hyundai i20", 1800m, "AP39GH3456",
                "Red", 5, "Petrol", true));

        rentalService.AddVehicle(
            new Bike(105, "Honda Activa", 500m, "AP39IJ7890",
                "Grey", 110, true, 45m));
    }

    private static void AddVehicle()
    {
        Console.WriteLine("\n1. Car");
        Console.WriteLine("2. Bike");
        Console.WriteLine("3. Truck");
        Console.Write("Select vehicle type: ");

        string type = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Vehicle ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid vehicle ID.");
            return;
        }

        Console.Write("Enter Vehicle Name: ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Rental Price Per Day: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price) ||
            price <= 0)
        {
            Console.WriteLine("Invalid rental price.");
            return;
        }

        Console.Write("Enter Registration Number: ");
        string registration = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Vehicle Color: ");
        string color = Console.ReadLine() ?? string.Empty;

        Vehicle? vehicle = null;

        switch (type)
        {
            case "1":
                Console.Write("Enter Number of Seats: ");
                if (!int.TryParse(Console.ReadLine(), out int seats))
                    return;

                Console.Write("Enter Fuel Type: ");
                string fuel = Console.ReadLine() ?? string.Empty;

                Console.Write("Is AC Available? (yes/no): ");
                bool ac = (Console.ReadLine() ?? "").Equals(
                    "yes", StringComparison.OrdinalIgnoreCase);

                vehicle = new Car(
                    id, name, price, registration, color,
                    seats, fuel, ac);
                break;

            case "2":
                Console.Write("Enter Engine Capacity: ");
                if (!int.TryParse(Console.ReadLine(), out int engine))
                    return;

                Console.Write("Is Helmet Available? (yes/no): ");
                bool helmet = (Console.ReadLine() ?? "").Equals(
                    "yes", StringComparison.OrdinalIgnoreCase);

                Console.Write("Enter Mileage: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal mileage))
                    return;

                vehicle = new Bike(
                    id, name, price, registration, color,
                    engine, helmet, mileage);
                break;

            case "3":
                Console.Write("Enter Loading Capacity: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal capacity))
                    return;

                Console.Write("Enter Number of Wheels: ");
                if (!int.TryParse(Console.ReadLine(), out int wheels))
                    return;

                Console.Write("Enter Maximum Load: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal load))
                    return;

                vehicle = new Truck(
                    id, name, price, registration, color,
                    capacity, wheels, load);
                break;

            default:
                Console.WriteLine("Invalid vehicle type.");
                return;
        }

        if (rentalService.SearchVehicle(id) != null)
        {
            Console.WriteLine("Vehicle ID already exists.");
            return;
        }

        rentalService.AddVehicle(vehicle);
    }

    private static void RegisterCustomer()
    {
        Console.Write("Enter Customer Name: ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Email: ");
        string email = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Phone Number: ");
        string phone = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age))
            return;

        Console.Write("Enter City: ");
        string city = Console.ReadLine() ?? string.Empty;

        Customer customer = rentalService.RegisterCustomer(
            name, email, phone, age, city);

        customer.DisplayCustomerDetails();

        Console.Write("Create a four-digit PIN: ");
        customer.CustomerPin = Console.ReadLine() ?? string.Empty;
    }

    private static void SearchVehicle()
    {
        Console.WriteLine("\n1. Search by Vehicle ID");
        Console.WriteLine("2. Search by Vehicle Name");
        Console.WriteLine("3. Search by Maximum Rental Price");
        Console.Write("Select search option: ");

        string choice = Console.ReadLine() ?? string.Empty;

        switch (choice)
        {
            case "1":
                Console.Write("Enter Vehicle ID: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    Vehicle? vehicle = rentalService.SearchVehicle(id);

                    if (vehicle != null)
                        vehicle.DisplayVehicleDetails();
                    else
                        Console.WriteLine("Vehicle not found.");
                }
                break;

            case "2":
                Console.Write("Enter Vehicle Name: ");
                string name = Console.ReadLine() ?? string.Empty;

                List<Vehicle> nameResults =
                    rentalService.SearchVehicle(name);

                foreach (Vehicle vehicle in nameResults)
                    vehicle.DisplayVehicleDetails();

                if (nameResults.Count == 0)
                    Console.WriteLine("No matching vehicles found.");

                break;

            case "3":
                Console.Write("Enter Maximum Price: ");
                if (decimal.TryParse(
                    Console.ReadLine(), out decimal maximumPrice))
                {
                    List<Vehicle> priceResults =
                        rentalService.SearchVehicle(maximumPrice);

                    foreach (Vehicle vehicle in priceResults)
                        vehicle.DisplayVehicleDetails();

                    if (priceResults.Count == 0)
                        Console.WriteLine("No matching vehicles found.");
                }
                break;

            default:
                Console.WriteLine("Invalid search option.");
                break;
        }
    }

    private static void BookVehicle()
    {
        Console.Write("Enter Vehicle ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            return;

        Console.Write("Enter Customer Name: ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Rental Days: ");
        if (!int.TryParse(Console.ReadLine(), out int days))
            return;

        Console.Write("Insurance Required? (yes/no): ");
        bool insurance = (Console.ReadLine() ?? "").Equals(
            "yes", StringComparison.OrdinalIgnoreCase);

        Console.Write("Enter Discount Percentage: ");
        if (!decimal.TryParse(
            Console.ReadLine(), out decimal discount))
            return;

        rentalService.BookVehicle(
            id, name, days, insurance, discount);
    }

    private static void ReturnVehicle()
    {
        Console.Write("Enter Booking ID: ");
        if (int.TryParse(Console.ReadLine(), out int bookingId))
        {
            rentalService.ReturnVehicle(bookingId);
        }
        else
        {
            Console.WriteLine("Invalid booking ID.");
        }
    }

    private static void CalculateRentalBill()
    {
        Console.Write("Enter Rental Price Per Day: ");
        if (!decimal.TryParse(
            Console.ReadLine(), out decimal price))
            return;

        Console.Write("Enter Rental Days: ");
        if (!int.TryParse(Console.ReadLine(), out int days))
            return;

        Console.Write("Enter Discount Percentage: ");
        if (!decimal.TryParse(
            Console.ReadLine(), out decimal discount))
            return;

        if (price <= 0 ||
            !Vehicle.ValidateRentalDays(days) ||
            discount < 0 ||
            discount > 100)
        {
            Console.WriteLine("Invalid bill details.");
            return;
        }

        Vehicle.CalculateRentalBill(
            price,
            days,
            out decimal baseAmount,
            out decimal gstAmount,
            out decimal finalAmount);

        decimal discountAmount = baseAmount * discount / 100;
        decimal taxableAmount = baseAmount - discountAmount;
        gstAmount = Vehicle.CalculateGST(taxableAmount);
        finalAmount = taxableAmount + gstAmount;

        Console.WriteLine("\n===== RENTAL BILL =====");
        Console.WriteLine("Base Amount: Rs. " + baseAmount);
        Console.WriteLine("Discount: Rs. " + discountAmount);
        Console.WriteLine("Taxable Amount: Rs. " + taxableAmount);
        Console.WriteLine("GST: Rs. " + gstAmount);
        Console.WriteLine("Final Amount: Rs. " + finalAmount);
    }

    private static void DemonstrateConcepts()
    {
        Console.WriteLine("\n===== C# CONCEPT DEMONSTRATION =====");

        Vehicle.DisplayCompanyDetails();

        Vehicle.DisplayRentalPrice(1500m);

        decimal additionalCharges =
            Vehicle.CalculateTotalAdditionalCharges(
                100m, 200m, 300m);

        Console.WriteLine(
            "Total Additional Charges: Rs. " + additionalCharges);

        Vehicle originalVehicle =
            new Vehicle(200, "Demo Vehicle", 1200m);

        Vehicle copiedVehicle = new Vehicle(originalVehicle);

        Console.WriteLine("\nCopy Constructor Demonstration:");
        copiedVehicle.DisplayVehicleDetails();

        Vehicle vehicleReference =
            new Car(201, "Demo Car", 2000m,
                "AP39XY1234", "Black", 5, "Petrol", true);

        Console.WriteLine("\nUpcasting Demonstration:");
        vehicleReference.DisplayVehicleDetails();

        if (vehicleReference is Car carReference)
        {
            Console.WriteLine("\nDowncasting Demonstration:");
            Console.WriteLine(
                "Car Seats: " + carReference.NumberOfSeats);
        }

        Console.WriteLine("\nStatic Method Overloading:");
        Console.WriteLine(
            "Bill: Rs. " + RentalService.CalculateBill(1000m));

        Console.WriteLine(
            "Bill: Rs. " + RentalService.CalculateBill(1000m, 3));

        Console.WriteLine(
            "Bill: Rs. " + RentalService.CalculateBill(1000m, 3, 10));

        Console.WriteLine("\nThis Keyword Demonstration:");
        originalVehicle.DisplayCurrentVehicle();

        Console.WriteLine("\nNamed Argument Demonstration:");
        rentalService.BookVehicle(
            vehicleId: 102,
            customerName: "Demo Customer",
            rentalDays: 2,
            insuranceRequired: false,
            discountPercentage: 5);
    }
}


using VehicleRentalSystem.Models;

namespace VehicleRentalSystem.Services;

public class RentalService
{
    private readonly List<Vehicle> vehicles = new();
    private readonly List<Customer> customers = new();
    private readonly List<Rental> rentals = new();

    private int nextBookingId = 1001;
    private int nextCustomerId = 1;

    public List<Vehicle> Vehicles
    {
        get { return vehicles; }
    }

    public List<Customer> Customers
    {
        get { return customers; }
    }

    public List<Rental> Rentals
    {
        get { return rentals; }
    }

    public void AddVehicle(Vehicle vehicle)
    {
        vehicles.Add(vehicle);
        Console.WriteLine("Vehicle added successfully!");
    }

    public void DisplayAllVehicles()
    {
        if (vehicles.Count == 0)
        {
            Console.WriteLine("No vehicles registered.");
            return;
        }

        foreach (Vehicle vehicle in vehicles)
        {
            vehicle.DisplayVehicleDetails();
        }
    }

    public void DisplayAvailableVehicles()
    {
        List<Vehicle> availableVehicles =
            vehicles.Where(vehicle => vehicle.IsAvailable).ToList();

        if (availableVehicles.Count == 0)
        {
            Console.WriteLine("No vehicles currently available.");
            return;
        }

        foreach (Vehicle vehicle in availableVehicles)
        {
            vehicle.DisplayVehicleDetails();
        }
    }

    public Customer RegisterCustomer(
        string customerName,
        string email,
        string phoneNumber,
        int age,
        string city)
    {
        Customer customer = new Customer(
            nextCustomerId++,
            customerName,
            email,
            phoneNumber,
            age,
            city
        );

        customers.Add(customer);

        Console.WriteLine("Customer registered successfully!");
        Console.WriteLine("Customer ID: " + customer.CustomerId);

        return customer;
    }

    public Vehicle? SearchVehicle(int vehicleId)
    {
        return vehicles.FirstOrDefault(
            vehicle => vehicle.VehicleId == vehicleId);
    }

    public List<Vehicle> SearchVehicle(string vehicleName)
    {
        return vehicles.Where(
            vehicle => vehicle.VehicleName.Contains(
                vehicleName,
                StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<Vehicle> SearchVehicle(decimal maximumPrice)
    {
        return vehicles.Where(
            vehicle => vehicle.RentalPricePerDay <= maximumPrice).ToList();
    }

    public Rental? BookVehicle(
        int vehicleId,
        string customerName,
        int rentalDays = 1,
        bool insuranceRequired = false,
        decimal discountPercentage = 0)
    {
        Vehicle? vehicle = SearchVehicle(vehicleId);

        if (vehicle == null)
        {
            Console.WriteLine("Vehicle not found.");
            return null;
        }

        if (!vehicle.IsAvailable)
        {
            Console.WriteLine("Vehicle is already rented.");
            return null;
        }

        if (!Vehicle.ValidateRentalDays(rentalDays))
        {
            Console.WriteLine("Invalid rental days. Maximum is 30 days.");
            return null;
        }

        if (discountPercentage < 0 || discountPercentage > 100)
        {
            Console.WriteLine("Invalid discount percentage.");
            return null;
        }

        Customer? customer = customers.FirstOrDefault(
            item => item.CustomerName.Equals(
                customerName,
                StringComparison.OrdinalIgnoreCase));

        if (customer == null)
        {
            customer = new Customer(
                nextCustomerId++,
                customerName,
                "Not Provided",
                "Not Provided",
                0,
                "Not Provided"
            );

            customers.Add(customer);
        }

        decimal additionalCharges = insuranceRequired ? 500m : 0m;

        Rental rental = new Rental(
            nextBookingId++,
            customer,
            vehicle,
            rentalDays,
            discountPercentage,
            additionalCharges
        );

        vehicle.RentVehicle();

        rentals.Add(rental);

        Vehicle.totalBookings++;
        Vehicle.totalRevenue += rental.FinalAmount;

        rental.DisplayRentalInvoice();

        return rental;
    }

    public bool ReturnVehicle(int bookingId)
    {
        Rental? rental = rentals.FirstOrDefault(
            item => item.BookingId == bookingId);

        if (rental == null)
        {
            Console.WriteLine("Booking not found.");
            return false;
        }

        if (rental.IsReturned)
        {
            Console.WriteLine("Vehicle has already been returned.");
            return false;
        }

        rental.Vehicle.ReturnVehicle();
        rental.IsReturned = true;

        Console.WriteLine("Booking returned successfully!");

        return true;
    }

    public static decimal CalculateBill(decimal price)
    {
        return price + Vehicle.CalculateGST(price);
    }

    public static decimal CalculateBill(decimal price, int days)
    {
        decimal amount = price * days;
        return amount + Vehicle.CalculateGST(amount);
    }

    public static decimal CalculateBill(
        decimal price,
        int days,
        decimal discount)
    {
        decimal amount = price * days;
        decimal discountAmount = amount * discount / 100;
        decimal taxableAmount = amount - discountAmount;

        return taxableAmount + Vehicle.CalculateGST(taxableAmount);
    }

    public void DisplayBooking(int bookingId, string customerName)
    {
        Rental? rental = rentals.FirstOrDefault(
            item => item.BookingId == bookingId &&
            item.Customer.CustomerName.Equals(
                customerName,
                StringComparison.OrdinalIgnoreCase));

        if (rental == null)
        {
            Console.WriteLine("Booking not found.");
            return;
        }

        rental.DisplayBookingDetails();
    }

    public void DisplayBooking(string customerName, int bookingId)
    {
        DisplayBooking(bookingId, customerName);
    }

    public void DisplayBookingHistory()
    {
        if (rentals.Count == 0)
        {
            Console.WriteLine("No booking history available.");
            return;
        }

        foreach (Rental rental in rentals)
        {
            rental.DisplayBookingDetails();
        }
    }

    public void DisplayCompanyStatistics()
    {
        Vehicle.DisplayCompanyDetails();
        Vehicle.DisplayStatistics();
    }
}

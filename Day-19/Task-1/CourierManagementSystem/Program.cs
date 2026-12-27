
using CourierManagement.Models;
using CourierManagement.Services;
using CourierManagement.Interfaces;
using CourierManagement.Exceptions;
using CourierManagement.Utilities;

namespace CourierManagementSystem;

public class Program
{
    private static readonly ShipmentService shipmentService = new();
    private static readonly DeliveryService deliveryService = new();

    public static void Main(string[] args)
    {
        SeedCustomers();

        bool running = true;

        while (running)
        {
            DisplayMenu();

            string choice = InputHelper.ReadString("Enter your choice: ");

            try
            {
                switch (choice)
                {
                    case "1":
                        RegisterCustomer();
                        break;

                    case "2":
                        BookDomesticShipment();
                        break;

                    case "3":
                        BookInternationalShipment();
                        break;

                    case "4":
                        BookExpressShipment();
                        break;

                    case "5":
                        shipmentService.DisplayAllShipments();
                        break;

                    case "6":
                        TrackShipment();
                        break;

                    case "7":
                        CalculateDeliveryCharges();
                        break;

                    case "8":
                        CalculatePackageDimensions();
                        break;

                    case "9":
                        UpdateDeliveryStatus();
                        break;

                    case "10":
                        CancelShipment();
                        break;

                    case "11":
                        shipmentService.DisplayShipmentStatistics();
                        break;

                    case "12":
                        DemonstrateCSharpConcepts();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Thank you for using Courier Management System!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
            catch (InvalidWeightException ex)
            {
                Console.WriteLine("\nException: InvalidWeightException");
                Console.WriteLine("Message: " + ex.Message);
            }
            catch (ShipmentNotFoundException ex)
            {
                Console.WriteLine("\nException: ShipmentNotFoundException");
                Console.WriteLine("Message: " + ex.Message);
            }
            catch (InvalidDestinationException ex)
            {
                Console.WriteLine("\nException: InvalidDestinationException");
                Console.WriteLine("Message: " + ex.Message);
            }
            catch (DeliveryLimitExceededException ex)
            {
                Console.WriteLine("\nException: DeliveryLimitExceededException");
                Console.WriteLine("Message: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("\nInvalid argument: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nUnexpected error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nOperation completed.");
            }
        }
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("       COURIER AND LOGISTICS SYSTEM");
        Console.WriteLine("========================================");
        Console.WriteLine("1. Register Customer");
        Console.WriteLine("2. Book Domestic Shipment");
        Console.WriteLine("3. Book International Shipment");
        Console.WriteLine("4. Book Express Shipment");
        Console.WriteLine("5. Display All Shipments");
        Console.WriteLine("6. Track Shipment");
        Console.WriteLine("7. Calculate Delivery Charges");
        Console.WriteLine("8. Calculate Package Dimensions");
        Console.WriteLine("9. Update Delivery Status");
        Console.WriteLine("10. Cancel Shipment");
        Console.WriteLine("11. Display Shipment Statistics");
        Console.WriteLine("12. Demonstrate C# Concepts");
        Console.WriteLine("0. Exit");
        Console.WriteLine("========================================");
    }

    private static void SeedCustomers()
    {
        shipmentService.RegisterCustomer(
            "Ravi Kumar",
            "ravi@gmail.com",
            "9876543210",
            "Vijayawada");

        shipmentService.RegisterCustomer(
            "Sai Kumar",
            "sai@gmail.com",
            "9876501234",
            "Hyderabad");

        shipmentService.RegisterCustomer(
            "Priya Reddy",
            "priya@gmail.com",
            "9123456780",
            "Guntur");
    }

    private static void RegisterCustomer()
    {
        Console.WriteLine("\n===== CUSTOMER REGISTRATION =====");

        string name = InputHelper.ReadString("Enter Customer Name: ");
        string email = InputHelper.ReadString("Enter Email: ");
        string phone = InputHelper.ReadString("Enter Phone Number: ");
        string address = InputHelper.ReadString("Enter Address: ");

        Customer customer = shipmentService.RegisterCustomer(
            name, email, phone, address);

        Console.WriteLine("\nCustomer Registration Successful!");
        Console.WriteLine(customer);
    }

    private static void ReadCommonShipmentDetails(
        out string sender,
        out string receiver,
        out string source,
        out string destination,
        out decimal weight)
    {
        sender = InputHelper.ReadString("Enter Sender Name: ");
        receiver = InputHelper.ReadString("Enter Receiver Name: ");
        source = InputHelper.ReadString("Enter Source: ");
        destination = InputHelper.ReadString("Enter Destination: ");

        while (true)
        {
            weight = InputHelper.ReadDecimal("Enter Package Weight (kg): ");

            try
            {
                if (weight <= 0 || weight > 50)
                {
                    throw new InvalidWeightException(
                        "Package weight must be greater than 0 and not exceed 50 kg.");
                }

                break;
            }
            catch (InvalidWeightException ex)
            {
                Console.WriteLine("\nException: InvalidWeightException");
                Console.WriteLine("Message: " + ex.Message);
                Console.WriteLine("Please enter a valid package weight.");
            }
        }
    }

    private static decimal ReadInsuranceCharge()
    {
        bool insured = InputHelper.ReadYesNo(
            "Do you want package insurance? (yes/no): ");

        return insured ? 100m : 0m;
    }

    private static void DisplayInvoice(
        Shipment shipment,
        decimal insuranceCharge,
        decimal customsCharge,
        decimal additionalShippingCharge)
    {
        decimal deliveryCharge = shipment.CalculateDeliveryCharge();

        decimal totalDeliveryCharge =
            deliveryCharge + additionalShippingCharge;

        var bill = shipmentService.CalculateShipmentBill(
            totalDeliveryCharge,
            insuranceCharge,
            0m);

        Console.WriteLine("\n========================================");
        Console.WriteLine("             SHIPMENT INVOICE");
        Console.WriteLine("========================================");
        Console.WriteLine("Shipment ID: " + shipment.ShipmentId);
        Console.WriteLine("Delivery Charge: Rs. " + deliveryCharge);

        if (customsCharge > 0)
        {
            Console.WriteLine(
                "Customs Charge: Rs. " + customsCharge +
                " (already included in delivery charge)");
        }

        Console.WriteLine(
            "Additional Shipping Charge: Rs. " +
            additionalShippingCharge);

        Console.WriteLine("Insurance Charge: Rs. " + insuranceCharge);
        Console.WriteLine("Subtotal: Rs. " + bill.Subtotal);
        Console.WriteLine("GST (18%): Rs. " + bill.GSTAmount);
        Console.WriteLine("Final Amount: Rs. " + bill.FinalAmount);
        Console.WriteLine("Shipment Booked Successfully!");
    }

    private static void BookDomesticShipment()
    {
        Console.WriteLine("\n===== DOMESTIC SHIPMENT BOOKING =====");

        ReadCommonShipmentDetails(
            out string sender,
            out string receiver,
            out string source,
            out string destination,
            out decimal weight);

        double distance = InputHelper.ReadDouble("Enter Distance (km): ");
        string state = InputHelper.ReadString("Enter State: ");

        if (distance <= 0)
            throw new ArgumentException("Distance must be greater than zero.");

        decimal insurance = ReadInsuranceCharge();

        string shipmentId = shipmentService.GenerateShipmentId();

        DomesticShipment shipment = new DomesticShipment(
            shipmentId,
            sender,
            receiver,
            source,
            destination,
            weight,
            distance,
            state);

        shipmentService.AddShipment(shipment);

        DisplayInvoice(shipment, insurance, 0m, 0m);
    }

    private static void BookInternationalShipment()
    {
        Console.WriteLine("\n===== INTERNATIONAL SHIPMENT BOOKING =====");

        ReadCommonShipmentDetails(
            out string sender,
            out string receiver,
            out string source,
            out string destination,
            out decimal weight);

        string country = InputHelper.ReadString(
            "Enter Destination Country: ");

        decimal customsCharge = InputHelper.ReadDecimal(
            "Enter Customs Charge: ");

        decimal shippingCharge = InputHelper.ReadDecimal(
            "Enter International Shipping Charge: ");

        if (customsCharge < 0 || shippingCharge < 0)
            throw new ArgumentException("Charges cannot be negative.");

        string shipmentId = shipmentService.GenerateShipmentId();

        InternationalShipment shipment = new InternationalShipment(
            shipmentId,
            sender,
            receiver,
            source,
            destination,
            weight,
            country,
            customsCharge,
            shippingCharge);

        decimal insurance = shipment.CalculateInsurance();

        shipmentService.AddShipment(shipment);

        DisplayInvoice(
            shipment,
            insurance,
            customsCharge,
            shippingCharge);

        deliveryService.DisplayInsurance(shipment);
    }

    private static void BookExpressShipment()
    {
        Console.WriteLine("\n===== EXPRESS SHIPMENT BOOKING =====");

        ReadCommonShipmentDetails(
            out string sender,
            out string receiver,
            out string source,
            out string destination,
            out decimal weight);

        double distance = InputHelper.ReadDouble("Enter Distance (km): ");
        string state = InputHelper.ReadString("Enter State: ");
        string priority = InputHelper.ReadString("Enter Priority Level: ");
        int hours = InputHelper.ReadInt("Enter Expected Delivery Hours: ");

        if (distance <= 0 || hours <= 0)
            throw new ArgumentException("Distance and hours must be positive.");

        decimal insurance = ReadInsuranceCharge();

        string shipmentId = shipmentService.GenerateShipmentId();

        ExpressShipment shipment = new ExpressShipment(
            shipmentId,
            sender,
            receiver,
            source,
            destination,
            weight,
            distance,
            state,
            priority,
            hours);

        shipmentService.AddShipment(shipment);

        DisplayInvoice(shipment, insurance, 0m, 0m);
    }

    private static void TrackShipment()
    {
        string shipmentId = InputHelper.ReadString(
            "Enter Shipment ID: ");

        shipmentService.TrackShipment(shipmentId);
    }

    private static void CalculateDeliveryCharges()
    {
        Console.WriteLine("\n===== DELIVERY CHARGE CALCULATOR =====");

        decimal weight = InputHelper.ReadDecimal(
            "Enter Package Weight (kg): ");

        if (weight <= 0 || weight > 50)
        {
            throw new InvalidWeightException(
                "Package weight must be greater than 0 and not exceed 50 kg.");
        }

        double distance = InputHelper.ReadDouble("Enter Distance (km): ");

        if (distance <= 0)
            throw new ArgumentException("Distance must be positive.");

        Console.WriteLine("\n1. Weight Only");
        Console.WriteLine("2. Weight and Distance");
        Console.WriteLine("3. Weight, Distance and Insurance");

        string choice = InputHelper.ReadString("Select option: ");

        decimal charge;

        switch (choice)
        {
            case "1":
                charge = shipmentService.CalculateCharge((double)weight);
                break;

            case "2":
                charge = shipmentService.CalculateCharge(
                    (double)weight, distance);
                break;

            case "3":
                decimal insurance = InputHelper.ReadDecimal(
                    "Enter Insurance Charge: ");

                if (insurance < 0)
                    throw new ArgumentException(
                        "Insurance charge cannot be negative.");

                charge = shipmentService.CalculateCharge(
                    (double)weight, distance, insurance);
                break;

            default:
                Console.WriteLine("Invalid option.");
                return;
        }

        Console.WriteLine("Calculated Delivery Charge: Rs. " + charge);
    }

    private static void CalculatePackageDimensions()
    {
        Console.WriteLine("\n===== PACKAGE DIMENSIONS =====");

        decimal length = InputHelper.ReadDecimal("Enter Length (cm): ");
        decimal width = InputHelper.ReadDecimal("Enter Width (cm): ");
        decimal height = InputHelper.ReadDecimal("Enter Height (cm): ");

        if (length <= 0 || width <= 0 || height <= 0)
            throw new ArgumentException(
                "All package dimensions must be greater than zero.");

        PackageDimensions original = new PackageDimensions(
            length, width, height);

        PackageDimensions copied = original;

        Console.WriteLine("\nOriginal Package:");
        original.DisplayDimensions();

        Console.WriteLine("\nEnter new dimensions for copied package:");

        copied.Length = InputHelper.ReadDecimal("Enter New Length: ");
        copied.Width = InputHelper.ReadDecimal("Enter New Width: ");
        copied.Height = InputHelper.ReadDecimal("Enter New Height: ");

        Console.WriteLine("\nOriginal Package After Copy Modification:");
        original.DisplayDimensions();

        Console.WriteLine("\nCopied Package:");
        copied.DisplayDimensions();

        IMeasurable measurable = original;

        Console.WriteLine("\nInterface Reference:");
        measurable.DisplayDimensions();
    }

    private static void UpdateDeliveryStatus()
    {
        string shipmentId = InputHelper.ReadString(
            "Enter Shipment ID: ");

        Console.WriteLine("\n1. Booked");
        Console.WriteLine("2. In Transit");
        Console.WriteLine("3. Out for Delivery");
        Console.WriteLine("4. Delivered");

        string choice = InputHelper.ReadString("Select Status: ");

        string status = choice switch
        {
            "1" => "Booked",
            "2" => "In Transit",
            "3" => "Out for Delivery",
            "4" => "Delivered",
            _ => throw new ArgumentException("Invalid status selection.")
        };

        shipmentService.UpdateShipmentStatus(shipmentId, status);
    }

    private static void CancelShipment()
    {
        string shipmentId = InputHelper.ReadString(
            "Enter Shipment ID: ");

        shipmentService.CancelShipment(shipmentId);
    }

    private static void DemonstrateCSharpConcepts()
    {
        Console.WriteLine("\n===== C# CONCEPT DEMONSTRATIONS =====");

        DemonstrateRecords();

        shipmentService.DisplayEarlyBindingDemonstration();

        DemonstrateLateBinding();

        DemonstrateInterfaces();

        shipmentService.DemonstrateDynamic();

        shipmentService.DemonstrateNullException();
        shipmentService.DemonstrateArrayException();
        shipmentService.DemonstrateDivideByZero();
        shipmentService.DemonstrateExceptionFilters();

        shipmentService.DisplayShipmentReport(
            "MissingShipmentReport.txt");
    }

    private static void DemonstrateRecords()
    {
        Console.WriteLine("\n===== RECORD DEMONSTRATION =====");

        Customer customer1 = new Customer(
            1,
            "Ravi Kumar",
            "ravi@gmail.com",
            "9876543210",
            "Vijayawada");

        Customer customer2 = new Customer(
            1,
            "Ravi Kumar",
            "ravi@gmail.com",
            "9876543210",
            "Vijayawada");

        Console.WriteLine("Customer 1: " +
            customer1.CustomerName + ", " + customer1.Address);

        Console.WriteLine("Customer 2: " +
            customer2.CustomerName + ", " + customer2.Address);

        Console.WriteLine(
            "Record Equality: " + (customer1 == customer2));

        Customer updatedCustomer = customer1 with
        {
            Address = "Hyderabad"
        };

        Console.WriteLine("Original Address: " + customer1.Address);
        Console.WriteLine("Updated Address: " + updatedCustomer.Address);

        Console.WriteLine("\nRecord ToString():");
        Console.WriteLine(customer1);
    }

    private static void DemonstrateLateBinding()
    {
        Console.WriteLine("\n===== LATE BINDING =====");

        Shipment domestic = new DomesticShipment(
            "TEST1001",
            "Ravi",
            "Sai",
            "Vijayawada",
            "Hyderabad",
            10m,
            275,
            "Telangana");

        Shipment international = new InternationalShipment(
            "TEST1002",
            "Ravi",
            "John",
            "Hyderabad",
            "London",
            5m,
            "United Kingdom",
            1000m,
            2000m);

        Shipment express = new ExpressShipment(
            "TEST1003",
            "Ravi",
            "Sai",
            "Vijayawada",
            "Hyderabad",
            10m,
            275,
            "Telangana",
            "High",
            12);

        Shipment[] shipmentTypes =
        {
            domestic,
            international,
            express
        };

        foreach (Shipment shipment in shipmentTypes)
        {
            shipment.DisplayShipmentDetails();

            Console.WriteLine(
                "Runtime Delivery Charge: Rs. " +
                shipment.CalculateDeliveryCharge());
        }
    }

    private static void DemonstrateInterfaces()
    {
        Console.WriteLine("\n===== INTERFACE DEMONSTRATION =====");

        ExpressShipment express = new ExpressShipment(
            "TEST2001",
            "Ravi",
            "Sai",
            "Vijayawada",
            "Hyderabad",
            10m,
            275,
            "Telangana",
            "High",
            12);

        InternationalShipment international =
            new InternationalShipment(
                "TEST2002",
                "Ravi",
                "John",
                "Hyderabad",
                "London",
                5m,
                "United Kingdom",
                1000m,
                2000m);

        ITrackable trackable = express;
        deliveryService.TrackShipment(trackable);

        IDeliverable deliverable = express;
        deliveryService.DeliverShipment(deliverable);

        IInsurable insurable = international;
        deliveryService.DisplayInsurance(insurable);

        IDeliverable internationalDelivery = international;
        deliveryService.DeliverShipment(internationalDelivery);
    }
}


using CourierManagement.Models;
using CourierManagement.Interfaces;
using CourierManagement.Exceptions;

namespace CourierManagement.Services;

public class ShipmentService
{
    private readonly Shipment?[] shipments = new Shipment?[100];
    private readonly Customer?[] customers = new Customer?[100];
    private readonly TrackingDetails?[] trackingRecords = new TrackingDetails?[100];

    private int shipmentCount;
    private int customerCount;
    private int trackingCount;
    private int nextShipmentId = 1001;

    private const int DAILY_BOOKING_LIMIT = 20;

    public int TotalShipments
    {
        get { return shipmentCount; }
    }

    public Shipment?[] GetAllShipments()
    {
        return shipments;
    }

    public Customer?[] GetAllCustomers()
    {
        return customers;
    }

    public Customer RegisterCustomer(
        string name,
        string email,
        string phone,
        string address)
    {
        if (customerCount >= customers.Length)
            throw new InvalidOperationException("Customer storage is full.");

        Customer customer = new Customer(
            customerCount + 1,
            name,
            email,
            phone,
            address);

        customers[customerCount] = customer;
        customerCount++;

        Console.WriteLine("Customer registered successfully!");
        Console.WriteLine(customer);

        return customer;
    }

    public string GenerateShipmentId()
    {
        return "SH" + nextShipmentId++;
    }

    public void AddShipment(Shipment shipment)
    {
        if (shipmentCount >= DAILY_BOOKING_LIMIT)
            throw new DeliveryLimitExceededException(
                "Daily shipment booking limit exceeded.");

        if (shipmentCount >= shipments.Length)
            throw new InvalidOperationException("Shipment storage is full.");

        shipments[shipmentCount] = shipment;
        shipmentCount++;

        AddTrackingRecord(shipment);

        Console.WriteLine("\nShipment Booked Successfully!");
        shipment.DisplayShipmentDetails();
    }

    private void AddTrackingRecord(Shipment shipment)
    {
        if (trackingCount >= trackingRecords.Length)
            return;

        TrackingDetails details = new TrackingDetails(
            shipment.ShipmentId,
            shipment.Source,
            shipment.DeliveryStatus,
            DateTime.Now);

        trackingRecords[trackingCount] = details;
        trackingCount++;
    }

    public Shipment FindShipment(string shipmentId)
    {
        Shipment? shipment = Array.Find(
            shipments,
            item => item != null &&
                    item.ShipmentId.Equals(
                        shipmentId,
                        StringComparison.OrdinalIgnoreCase));

        if (shipment == null)
            throw new ShipmentNotFoundException(
                "Shipment not found. Please enter a valid shipment ID.");

        return shipment;
    }

    public void DisplayAllShipments()
    {
        if (shipmentCount == 0)
        {
            Console.WriteLine("No shipments available.");
            return;
        }

        for (int i = 0; i < shipmentCount; i++)
        {
            shipments[i]?.DisplayShipmentDetails();
        }
    }

    public void TrackShipment(string shipmentId)
    {
        Shipment shipment = FindShipment(shipmentId);

        if (shipment.DeliveryStatus == "Cancelled")
            throw new ShipmentNotFoundException(
                "Shipment not found. Please enter a valid shipment ID.");

        if (shipment is ITrackable trackable)
        {
            trackable.TrackShipment();
            Console.WriteLine(
                "Current Location: " + trackable.GetCurrentLocation());
        }
        else
        {
            Console.WriteLine("Shipment ID: " + shipment.ShipmentId);
            Console.WriteLine("Current Status: " + shipment.DeliveryStatus);
            Console.WriteLine("Current Location: " + shipment.Source);
        }

        DisplayTrackingInformation(
            trackingRecords.FirstOrDefault(
                item => item != null &&
                        item.TrackingId == shipmentId)
            ?? new TrackingDetails(
                shipmentId,
                shipment.Source,
                shipment.DeliveryStatus,
                DateTime.Now));
    }

    public decimal CalculateCharge(double weight)
    {
        return (decimal)weight * 50m;
    }

    public decimal CalculateCharge(double weight, double distance)
    {
        return (decimal)weight * 50m +
               (decimal)distance * 2m;
    }

    public decimal CalculateCharge(
        double weight,
        double distance,
        decimal insuranceCharge)
    {
        return (decimal)weight * 50m +
               (decimal)distance * 2m +
               insuranceCharge;
    }

    public (decimal Subtotal, decimal GSTAmount, decimal FinalAmount)
        CalculateShipmentBill(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
    {
        decimal subtotal =
            deliveryCharge + insuranceCharge + customsCharge;

        decimal gstAmount = subtotal * 18m / 100m;

        decimal finalAmount = subtotal + gstAmount;

        return (subtotal, gstAmount, finalAmount);
    }

    public (
        int TotalShipments,
        int DeliveredShipments,
        int PendingShipments,
        int CancelledShipments)
        GetShipmentStatistics()
    {
        int delivered = 0;
        int cancelled = 0;
        int pending = 0;

        for (int i = 0; i < shipmentCount; i++)
        {
            Shipment? shipment = shipments[i];

            if (shipment == null)
                continue;

            if (shipment.DeliveryStatus == "Delivered")
                delivered++;
            else if (shipment.DeliveryStatus == "Cancelled")
                cancelled++;
            else
                pending++;
        }

        return (shipmentCount, delivered, pending, cancelled);
    }

    public void DisplayShipmentStatistics()
    {
        var statistics = GetShipmentStatistics();

        Console.WriteLine("\n===== SHIPMENT STATISTICS =====");
        Console.WriteLine("Total Shipments: " + statistics.TotalShipments);
        Console.WriteLine("Delivered Shipments: " + statistics.DeliveredShipments);
        Console.WriteLine("Pending Shipments: " + statistics.PendingShipments);
        Console.WriteLine("Cancelled Shipments: " + statistics.CancelledShipments);

        var (
            total,
            delivered,
            pending,
            cancelled) = GetShipmentStatistics();

        Console.WriteLine("\nTuple Deconstruction:");
        Console.WriteLine("Total: " + total);
        Console.WriteLine("Delivered: " + delivered);
        Console.WriteLine("Pending: " + pending);
        Console.WriteLine("Cancelled: " + cancelled);
    }

    public void UpdateShipmentStatus(string shipmentId, string status)
    {
        Shipment shipment = FindShipment(shipmentId);

        shipment.UpdateDeliveryStatus(status);

        AddTrackingRecord(shipment);
    }

    public void CancelShipment(string shipmentId)
    {
        Shipment shipment = FindShipment(shipmentId);

        if (shipment.DeliveryStatus == "Delivered")
        {
            Console.WriteLine("Delivered shipments cannot be cancelled.");
            return;
        }

        if (shipment.DeliveryStatus == "Cancelled")
        {
            Console.WriteLine("Shipment is already cancelled.");
            return;
        }

        shipment.UpdateDeliveryStatus("Cancelled");
        AddTrackingRecord(shipment);

        Console.WriteLine("Shipment cancelled successfully.");
    }

    public void DisplayTrackingInformation(dynamic information)
    {
        Console.WriteLine("\n===== TRACKING INFORMATION =====");
        Console.WriteLine("Value: " + information);
        Console.WriteLine("Runtime Type: " +
            (information?.GetType().Name ?? "null"));
    }

    public void DemonstrateDynamic()
    {
        dynamic trackingId = 1001;
        DisplayTrackingInformation(trackingId);

        trackingId = "SH1002";
        DisplayTrackingInformation(trackingId);

        trackingId = new TrackingDetails(
            "SH1003",
            "Hyderabad",
            "In Transit",
            DateTime.Now);

        DisplayTrackingInformation(trackingId);

        trackingId = true;
        DisplayTrackingInformation(trackingId);

        try
        {
            trackingId = 1001;
            Console.WriteLine(trackingId.InvalidMember);
        }
        catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        {
            Console.WriteLine("Runtime binding error handled successfully.");
        }
    }

    public void DisplayEarlyBindingDemonstration()
    {
        Console.WriteLine("\n===== METHOD OVERLOADING =====");

        Console.WriteLine(
            "Weight Only: Rs. " + CalculateCharge(10));

        Console.WriteLine(
            "Weight and Distance: Rs. " + CalculateCharge(10, 100));

        Console.WriteLine(
            "Weight, Distance and Insurance: Rs. " +
            CalculateCharge(10, 100, 200m));
    }

    public void DisplayShipmentReport(string fileName)
    {
        try
        {
            string report = File.ReadAllText(fileName);
            Console.WriteLine(report);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Shipment report file was not found.");
        }
        finally
        {
            Console.WriteLine("Report operation completed.");
        }
    }

    public void DemonstrateArrayException()
    {
        try
        {
            Shipment? shipment = shipments[shipmentCount + 5];

            Console.WriteLine(shipment!.ShipmentId);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Invalid shipment array index handled.");
        }
        finally
        {
            Console.WriteLine("Array operation completed.");
        }
    }

    public void DemonstrateNullException()
    {
        try
        {
            Shipment? shipment = null;
            Console.WriteLine(shipment!.ShipmentId);
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("Uninitialized shipment reference handled.");
        }
        finally
        {
            Console.WriteLine("Null reference test completed.");
        }
    }

    public void DemonstrateDivideByZero()
    {
        try
        {
            int deliveryCharge = 1000;
            int shipmentCount = 0;

            int averageCharge = deliveryCharge / shipmentCount;

            Console.WriteLine(averageCharge);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide delivery charge by zero.");
        }
        finally
        {
            Console.WriteLine("Division operation completed.");
        }
    }

    public void DemonstrateExceptionFilters()
    {
        try
        {
            throw new ArgumentException("Invalid shipment argument.");
        }
        catch (ArgumentException ex) when (
            ex.Message.Contains("shipment"))
        {
            Console.WriteLine("Shipment argument error: " + ex.Message);
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Invalid argument supplied.");
        }
        finally
        {
            Console.WriteLine("Exception filter test completed.");
        }
    }
}

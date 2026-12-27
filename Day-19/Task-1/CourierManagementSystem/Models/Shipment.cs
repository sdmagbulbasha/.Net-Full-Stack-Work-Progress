
namespace CourierManagement.Models;

public class Shipment
{
    private decimal weight;

    public string ShipmentId { get; set; }
    public string SenderName { get; set; }
    public string ReceiverName { get; set; }
    public string Source { get; set; }
    public string Destination { get; set; }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value <= 0 || value > 50)
                throw new CourierManagement.Exceptions.InvalidWeightException(
                    "Package weight must be greater than 0 and not exceed 50 kg.");

            weight = value;
        }
    }

    public DateTime BookingDate { get; set; }
    public string DeliveryStatus { get; set; }

    public Shipment(
        string shipmentId,
        string senderName,
        string receiverName,
        string source,
        string destination,
        decimal weight)
    {
        if (string.IsNullOrWhiteSpace(destination) ||
            string.IsNullOrWhiteSpace(source) ||
            source.Equals(destination, StringComparison.OrdinalIgnoreCase))
        {
            throw new CourierManagement.Exceptions.InvalidDestinationException(
                "Please provide a valid shipment destination.");
        }

        ShipmentId = shipmentId;
        SenderName = senderName;
        ReceiverName = receiverName;
        Source = source;
        Destination = destination;
        Weight = weight;
        BookingDate = DateTime.Now;
        DeliveryStatus = "Booked";
    }

    public virtual decimal CalculateDeliveryCharge()
    {
        return Weight * 50m;
    }

    public virtual void DisplayShipmentDetails()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("       SHIPMENT BOOKING DETAILS");
        Console.WriteLine("========================================");
        Console.WriteLine("Shipment ID: " + ShipmentId);
        Console.WriteLine("Sender Name: " + SenderName);
        Console.WriteLine("Receiver Name: " + ReceiverName);
        Console.WriteLine("Source: " + Source);
        Console.WriteLine("Destination: " + Destination);
        Console.WriteLine("Package Weight: " + Weight + " kg");
        Console.WriteLine("Booking Date: " + BookingDate);
        Console.WriteLine("Delivery Status: " + DeliveryStatus);
    }

    public virtual void UpdateDeliveryStatus(string status)
    {
        string[] validStatuses =
        {
            "Booked",
            "In Transit",
            "Out for Delivery",
            "Delivered",
            "Cancelled"
        };

        if (!validStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Invalid delivery status.");

        DeliveryStatus = status;
        Console.WriteLine("Delivery status updated successfully.");
    }
}

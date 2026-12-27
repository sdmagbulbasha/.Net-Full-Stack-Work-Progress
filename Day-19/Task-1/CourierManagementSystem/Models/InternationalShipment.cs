
using CourierManagement.Interfaces;

namespace CourierManagement.Models;

public class InternationalShipment : Shipment, ITrackable, IInsurable, IDeliverable
{
    public string DestinationCountry { get; set; }

    public decimal CustomsCharge { get; set; }

    public decimal InternationalShippingCharge { get; set; }

    public InternationalShipment(
        string shipmentId,
        string senderName,
        string receiverName,
        string source,
        string destination,
        decimal weight,
        string destinationCountry,
        decimal customsCharge,
        decimal internationalShippingCharge)
        : base(
            shipmentId,
            senderName,
            receiverName,
            source,
            destination,
            weight)
    {
        DestinationCountry = destinationCountry;
        CustomsCharge = customsCharge;
        InternationalShippingCharge = internationalShippingCharge;
    }

    public override decimal CalculateDeliveryCharge()
    {
        return (Weight * 500m) + CustomsCharge;
    }

    public override void DisplayShipmentDetails()
    {
        base.DisplayShipmentDetails();

        Console.WriteLine("Shipment Type: International");
        Console.WriteLine("Destination Country: " + DestinationCountry);
        Console.WriteLine("Customs Charge: Rs. " + CustomsCharge);
        Console.WriteLine(
            "International Shipping Charge: Rs. " +
            InternationalShippingCharge);
        Console.WriteLine(
            "Delivery Charge: Rs. " + CalculateDeliveryCharge());
    }

    public void TrackShipment()
    {
        Console.WriteLine("Tracking International Shipment: " + ShipmentId);
        Console.WriteLine("Current Status: " + DeliveryStatus);
    }

    public string GetCurrentLocation()
    {
        return DeliveryStatus switch
        {
            "Booked" => Source,
            "In Transit" => "International Transit Hub",
            "Out for Delivery" => Destination,
            "Delivered" => Destination,
            "Cancelled" => Source,
            _ => "Location unavailable"
        };
    }

    public decimal CalculateInsurance()
    {
        return Weight * 100m;
    }

    public void DisplayInsuranceDetails()
    {
        Console.WriteLine("International Insurance Charge: Rs. " +
            CalculateInsurance());
    }

    public void DeliverShipment()
    {
        UpdateDeliveryStatus("Delivered");
        Console.WriteLine("International shipment delivered successfully.");
    }

    public void UpdateDeliveryStatus()
    {
        Console.Write("Enter new delivery status: ");
        string status = Console.ReadLine() ?? string.Empty;

        base.UpdateDeliveryStatus(status);
    }
}



using CourierManagement.Interfaces;
using CourierManagement.Models;

namespace CourierManagement.Services;

public class DeliveryService
{
    public void TrackShipment(ITrackable shipment)
    {
        shipment.TrackShipment();

        Console.WriteLine(
            "Current Location: " + shipment.GetCurrentLocation());
    }

    public decimal CalculateInsurance(IInsurable shipment)
    {
        return shipment.CalculateInsurance();
    }

    public void DisplayInsurance(IInsurable shipment)
    {
        shipment.DisplayInsuranceDetails();
    }

    public void DeliverShipment(IDeliverable shipment)
    {
        shipment.DeliverShipment();
    }

    public void UpdateShipment(IDeliverable shipment)
    {
        shipment.UpdateDeliveryStatus();
    }

    public void DisplayDeliveryInformation(Shipment shipment)
    {
        Console.WriteLine("\n===== DELIVERY INFORMATION =====");
        Console.WriteLine("Shipment ID: " + shipment.ShipmentId);
        Console.WriteLine("Sender: " + shipment.SenderName);
        Console.WriteLine("Receiver: " + shipment.ReceiverName);
        Console.WriteLine("Status: " + shipment.DeliveryStatus);
        Console.WriteLine(
            "Delivery Charge: Rs. " +
            shipment.CalculateDeliveryCharge());
    }
}

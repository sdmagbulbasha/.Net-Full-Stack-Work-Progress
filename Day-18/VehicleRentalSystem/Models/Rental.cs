
namespace VehicleRentalSystem.Models;

public class Rental
{
    public int BookingId { get; set; }

    public Customer Customer { get; set; }

    public Vehicle Vehicle { get; set; }

    public int RentalDays { get; set; }

    public decimal BaseRentalAmount { get; set; }

    public decimal VehicleSpecificCharge { get; set; }

    public decimal AdditionalCharges { get; set; }

    public decimal DiscountPercentage { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal Subtotal { get; set; }

    public decimal TaxableAmount { get; set; }

    public decimal GSTAmount { get; set; }

    public decimal FinalAmount { get; set; }

    public bool IsReturned { get; set; }

    public Rental(
        int bookingId,
        Customer customer,
        Vehicle vehicle,
        int rentalDays,
        decimal discountPercentage = 0,
        decimal additionalCharges = 0)
    {
        BookingId = bookingId;
        Customer = customer;
        Vehicle = vehicle;
        RentalDays = rentalDays;
        DiscountPercentage = discountPercentage;
        AdditionalCharges = additionalCharges;

        BaseRentalAmount = vehicle.RentalPricePerDay * rentalDays;

        VehicleSpecificCharge =
            vehicle.CalculateRental(rentalDays) - BaseRentalAmount;

        Subtotal =
            BaseRentalAmount + VehicleSpecificCharge + AdditionalCharges;

        DiscountAmount =
            Subtotal * DiscountPercentage / 100;

        TaxableAmount = Subtotal - DiscountAmount;

        GSTAmount = Vehicle.CalculateGST(TaxableAmount);

        FinalAmount = TaxableAmount + GSTAmount;

        IsReturned = false;
    }

    public void DisplayRentalInvoice()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("             RENTAL INVOICE");
        Console.WriteLine("========================================");

        Console.WriteLine("Booking ID: " + BookingId);
        Console.WriteLine("Customer Name: " + Customer.CustomerName);
        Console.WriteLine("Phone Number: " + Customer.PhoneNumber);
        Console.WriteLine("Vehicle ID: " + Vehicle.VehicleId);
        Console.WriteLine("Vehicle Name: " + Vehicle.VehicleName);
        Console.WriteLine("Rental Days: " + RentalDays);

        Console.WriteLine("----------------------------------------");

        Console.WriteLine(
            "Base Rental Amount: Rs. " + BaseRentalAmount);

        Console.WriteLine(
            "Vehicle Specific Charge: Rs. " + VehicleSpecificCharge);

        Console.WriteLine(
            "Additional Charges: Rs. " + AdditionalCharges);

        Console.WriteLine(
            "Subtotal: Rs. " + Subtotal);

        Console.WriteLine(
            "Discount (" + DiscountPercentage + "%): Rs. " + DiscountAmount);

        Console.WriteLine(
            "Taxable Amount: Rs. " + TaxableAmount);

        Console.WriteLine(
            "GST (18%): Rs. " + GSTAmount);

        Console.WriteLine("----------------------------------------");

        Console.WriteLine(
            "Final Rental Amount: Rs. " + FinalAmount);

        Console.WriteLine("========================================");

        Console.WriteLine("Vehicle Booked Successfully!");
    }

    public void DisplayBookingDetails()
    {
        Console.WriteLine("\nBooking ID: " + BookingId);
        Console.WriteLine("Customer: " + Customer.CustomerName);
        Console.WriteLine("Vehicle: " + Vehicle.VehicleName);
        Console.WriteLine("Rental Days: " + RentalDays);
        Console.WriteLine("Final Amount: Rs. " + FinalAmount);
        Console.WriteLine("Status: " +
            (IsReturned ? "Returned" : "Active"));
    }
}

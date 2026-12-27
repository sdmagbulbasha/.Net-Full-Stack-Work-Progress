
namespace VehicleRentalSystem.Models;

public class Customer
{
    private string customerPin = string.Empty;

    public int CustomerId { get; set; }

    public string CustomerName { get; set; }

    public string CustomerEmail { get; set; }

    public string PhoneNumber { get; set; }

    public int Age { get; set; }

    public string City { get; set; }

    public Customer()
    {
        CustomerId = 0;
        CustomerName = "Unknown";
        CustomerEmail = "Not Provided";
        PhoneNumber = "Not Provided";
        Age = 0;
        City = "Not Provided";
    }

    public Customer(
        int customerId,
        string customerName,
        string email,
        string phoneNumber,
        int age,
        string city)
    {
        CustomerId = customerId;
        CustomerName = customerName;
        CustomerEmail = email;
        PhoneNumber = phoneNumber;
        Age = age;
        City = city;
    }

    public string CustomerPin
    {
        set
        {
            if (value.Length == 4 &&
                value.All(char.IsDigit))
            {
                customerPin = value;
            }
            else
            {
                Console.WriteLine(
                    "Invalid PIN! PIN must contain exactly four digits."
                );
            }
        }
    }

    public static Customer RegisterCustomer(
        string customerName,
        string email,
        string phoneNumber,
        int age,
        string city)
    {
        Customer customer = new Customer(
            new Random().Next(1001, 9999),
            customerName,
            email,
            phoneNumber,
            age,
            city
        );

        Console.WriteLine("\nCustomer Registered Successfully!");
        Console.WriteLine("Customer ID: " + customer.CustomerId);
        Console.WriteLine("Customer Name: " + customer.CustomerName);
        Console.WriteLine("Email: " + customer.CustomerEmail);
        Console.WriteLine("Phone Number: " + customer.PhoneNumber);
        Console.WriteLine("Age: " + customer.Age);
        Console.WriteLine("City: " + customer.City);

        return customer;
    }

    public void DisplayCustomerDetails()
    {
        Console.WriteLine("\n===== CUSTOMER DETAILS =====");
        Console.WriteLine("Customer ID: " + CustomerId);
        Console.WriteLine("Customer Name: " + CustomerName);
        Console.WriteLine("Email: " + CustomerEmail);
        Console.WriteLine("Phone Number: " + PhoneNumber);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("City: " + City);
    }
}

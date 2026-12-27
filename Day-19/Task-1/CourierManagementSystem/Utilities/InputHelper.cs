
namespace CourierManagement.Utilities;

public static class InputHelper
{
    public static string ReadString(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Input cannot be empty. Please try again.");
        }
    }

    public static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            try
            {
                return int.Parse(input ?? string.Empty);
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid whole number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number is outside the allowed range.");
            }
            finally
            {
                Console.WriteLine("Input operation completed.");
            }
        }
    }

    public static decimal ReadDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            try
            {
                return decimal.Parse(input ?? string.Empty);
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid numeric value.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number is outside the decimal range.");
            }
            finally
            {
                Console.WriteLine("Input operation completed.");
            }
        }
    }

    public static double ReadDouble(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            try
            {
                return double.Parse(input ?? string.Empty);
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid numeric value.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number is outside the allowed range.");
            }
            finally
            {
                Console.WriteLine("Input operation completed.");
            }
        }
    }

    public static bool ReadYesNo(string message)
    {
        while (true)
        {
            string input = ReadString(message);

            if (input.Equals("yes", StringComparison.OrdinalIgnoreCase))
                return true;

            if (input.Equals("no", StringComparison.OrdinalIgnoreCase))
                return false;

            Console.WriteLine("Please enter yes or no.");
        }
    }
}

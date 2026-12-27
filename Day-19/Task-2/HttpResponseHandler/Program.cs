
using HttpResponseHandler.Services;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Exceptions.Redirection;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;

namespace HttpResponseHandler;

public class Program
{
    private static readonly HttpResponseService service = new();

    public static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       HTTP RESPONSE HANDLING SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Simulate Successful Response");
            Console.WriteLine("2. Simulate Redirection Response");
            Console.WriteLine("3. Simulate Client-Side Error");
            Console.WriteLine("4. Simulate Server-Side Error");
            Console.WriteLine("5. Enter Custom HTTP Status Code");
            Console.WriteLine("6. Display Request History");
            Console.WriteLine("7. Display Response Statistics");
            Console.WriteLine("8. Exit");
            Console.Write("\nEnter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input. Enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    DisplayStatusCodes("Successful Responses", new[] { 200, 201, 202, 204 });
                    ProcessSelectedRequest();
                    break;

                case 2:
                    DisplayStatusCodes("Redirection Responses", new[] { 301, 302, 303, 304, 307, 308 });
                    ProcessSelectedRequest();
                    break;

                case 3:
                    DisplayStatusCodes("Client-Side Errors", new[] { 400, 401, 403, 404, 405, 408, 409, 422, 429 });
                    ProcessSelectedRequest();
                    break;

                case 4:
                    DisplayStatusCodes("Server-Side Errors", new[] { 500, 501, 502, 503, 504 });
                    ProcessSelectedRequest();
                    break;

                case 5:
                    Console.Write("\nEnter HTTP Status Code: ");

                    if (int.TryParse(Console.ReadLine(), out int statusCode))
                        ExecuteRequest(statusCode);
                    else
                        Console.WriteLine("Invalid status code.");

                    break;

                case 6:
                    service.DisplayRequestHistory();
                    break;

                case 7:
                    DisplayStatistics();
                    break;

                case 8:
                    running = false;
                    Console.WriteLine("Thank you for using HTTP Response Handling System.");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    private static void DisplayStatusCodes(string category, int[] codes)
    {
        Console.WriteLine($"\n========== {category.ToUpper()} ==========");

        foreach (int code in codes)
        {
            Console.WriteLine($"{code} - {GetStatusName(code)}");
        }
    }

    private static void ProcessSelectedRequest()
    {
        Console.Write("\nEnter HTTP Status Code: ");

        if (!int.TryParse(Console.ReadLine(), out int statusCode))
        {
            Console.WriteLine("Invalid status code.");
            return;
        }

        ExecuteRequest(statusCode);
    }

    private static void ExecuteRequest(int statusCode)
    {
        string requestUrl = GetRequestUrl(statusCode);
        string method = "GET";

        if (statusCode == 307 || statusCode == 308)
        {
            Console.Write("Enter HTTP Method (GET/POST/PUT/DELETE): ");
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                method = input.ToUpper();
        }

        Console.WriteLine("\nProcessing HTTP Request...");

        try
        {
            try
            {
                ApiResponsePlaceholder(statusCode, requestUrl, method);
            }
            catch (UnauthorizedException ex) when (ex.StatusCode == 401)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
                throw;
            }
            catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
                throw;
            }
            catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
            {
                DisplayException("SERVER-SIDE ERROR", ex);
                throw;
            }
            catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
            {
                DisplayException("SERVER-SIDE ERROR", ex);
                throw;
            }
            catch (RedirectionException ex)
            {
                DisplayRedirection(ex);
                throw;
            }
            catch (ClientErrorException ex)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
                throw;
            }
            catch (ServerErrorException ex)
            {
                DisplayException("SERVER-SIDE ERROR", ex);
                throw;
            }
            catch (HttpResponseException ex)
            {
                DisplayException("HTTP RESPONSE ERROR", ex);
                throw;
            }
        }
        catch (HttpResponseException)
        {
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"\nInvalid Status Code: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nUnexpected Error: {ex.Message}");
        }
    }

    private static void ApiResponsePlaceholder(int statusCode, string requestUrl, string method)
    {
        var response = service.ProcessRequest(statusCode, requestUrl, method);
        service.DisplayResponse(response);
    }

    private static void DisplayException(string category, HttpResponseException ex)
    {
        Console.WriteLine($"\n======================================== {category}");
        Console.WriteLine($"Request URL : {ex.RequestUrl}");
        Console.WriteLine($"Status Code : {ex.StatusCode}");
        Console.WriteLine($"Status Name : {ex.StatusName}");
        Console.WriteLine($"Exception : {ex.GetType().Name}");
        Console.WriteLine($"Message : {ex.Message}");
    }

    private static void DisplayRedirection(RedirectionException ex)
    {
        Console.WriteLine("\n======================================== REDIRECTION RESPONSE");
        Console.WriteLine($"Original URL : {ex.RequestUrl}");
        Console.WriteLine($"Redirect URL : {ex.RedirectUrl}");
        Console.WriteLine($"Status Code : {ex.StatusCode}");
        Console.WriteLine($"Status Name : {ex.StatusName}");
        Console.WriteLine($"Message : {ex.Message}");
    }

    private static void DisplayStatistics()
    {
        var statistics = service.GetResponseStatistics();

        Console.WriteLine("\n========================================");
        Console.WriteLine("          RESPONSE STATISTICS");
        Console.WriteLine("========================================");
        Console.WriteLine($"Total Requests : {statistics.TotalRequests}");
        Console.WriteLine($"Successful Responses : {statistics.SuccessfulResponses}");
        Console.WriteLine($"Redirection Responses : {statistics.RedirectionResponses}");
        Console.WriteLine($"Client-Side Errors : {statistics.ClientSideErrors}");
        Console.WriteLine($"Server-Side Errors : {statistics.ServerSideErrors}");
    }

    private static string GetRequestUrl(int statusCode)
    {
        return statusCode switch
        {
            200 or 204 => "/api/profile",
            201 => "/api/users",
            202 => "/api/orders",
            301 or 302 or 303 or 307 or 308 => "/api/v1/profile",
            304 => "/api/cache/resource",
            400 or 422 => "/api/register",
            401 => "/api/login",
            403 => "/api/admin/dashboard",
            404 => "/api/resources/999",
            405 => "/api/resources",
            408 => "/api/request",
            409 => "/api/register",
            429 => "/api/login",
            500 => "/api/database",
            501 => "/api/unsupported",
            502 => "/api/external-service",
            503 => "/api/reports",
            504 => "/api/gateway",
            _ => "/api/custom"
        };
    }

    private static string GetStatusName(int statusCode)
    {
        return statusCode switch
        {
            200 => "OK",
            201 => "Created",
            202 => "Accepted",
            204 => "No Content",
            301 => "Moved Permanently",
            302 => "Found",
            303 => "See Other",
            304 => "Not Modified",
            307 => "Temporary Redirect",
            308 => "Permanent Redirect",
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            405 => "Method Not Allowed",
            408 => "Request Timeout",
            409 => "Conflict",
            422 => "Unprocessable Content",
            429 => "Too Many Requests",
            500 => "Internal Server Error",
            501 => "Not Implemented",
            502 => "Bad Gateway",
            503 => "Service Unavailable",
            504 => "Gateway Timeout",
            _ => "Unknown Status"
        };
    }
}


using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Exceptions.Redirection;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;

namespace HttpResponseHandler.Services;

public class HttpResponseService
{
    private static int totalRequests;
    private static int successfulResponses;
    private static int redirectionResponses;
    private static int clientSideErrors;
    private static int serverSideErrors;

    private readonly List<string> requestHistory = new();
    private readonly Dictionary<string, ApiResponse> cache = new();

    public ApiResponse ProcessRequest(int statusCode, string requestUrl, string method = "GET")
    {
        totalRequests++;

        try
        {
            ApiResponse response = HandleResponse(statusCode, requestUrl, method);

            if (response.StatusCode >= 200 && response.StatusCode <= 299)
                successfulResponses++;
            else if (response.StatusCode == 304)
                redirectionResponses++;

            requestHistory.Add($"{requestUrl} - {response.StatusCode} - {response.StatusName}");

            return response;
        }
        catch (RedirectionException ex)
        {
            redirectionResponses++;
            requestHistory.Add($"{requestUrl} - {ex.StatusCode} - {ex.StatusName}");
            throw;
        }
        catch (ClientErrorException ex)
        {
            clientSideErrors++;
            requestHistory.Add($"{requestUrl} - {ex.StatusCode} - {ex.StatusName}");
            throw;
        }
        catch (ServerErrorException ex)
        {
            serverSideErrors++;
            requestHistory.Add($"{requestUrl} - {ex.StatusCode} - {ex.StatusName}");
            throw;
        }
        finally
        {
            Console.WriteLine("\nRequest execution completed.");
            Console.WriteLine($"Request execution timestamp: {DateTime.Now}");
            Console.WriteLine($"Total processed requests: {totalRequests}");
        }
    }

    public ApiResponse HandleResponse(int statusCode, string requestUrl, string method = "GET")
    {
        switch (statusCode)
        {
            case 200:
                return CreateResponse(200, "OK", "Request processed successfully.", new { Result = "Success" }, requestUrl);

            case 201:
                return CreateResponse(201, "Created", "Resource created successfully.", new { Result = "Created" }, requestUrl);

            case 202:
                return CreateResponse(202, "Accepted", "Request accepted for processing.", new { Result = "Accepted" }, requestUrl);

            case 204:
                return CreateResponse(204, "No Content", "Request processed successfully with no content.", null, requestUrl);

            case 301:
                RedirectRequest(statusCode, requestUrl, "/api/v2/profile");
                break;

            case 302:
                RedirectRequest(statusCode, requestUrl, "/api/temporary/profile");
                break;

            case 303:
                RedirectRequest(statusCode, requestUrl, "/api/other/profile");
                break;

            case 304:
                if (cache.TryGetValue(requestUrl, out ApiResponse? cachedResponse))
                {
                    Console.WriteLine("Resource has not changed. Reusing cached response.");

                    return CreateResponse(
                        304,
                        "Not Modified",
                        "Cached resource has not changed.",
                        cachedResponse.Data,
                        requestUrl
                    );
                }

                Console.WriteLine("No cached resource found. Generating fresh response.");

                return CreateResponse(
                    200,
                    "OK",
                    "Fresh response generated because no cached resource was found.",
                    new { Result = "Fresh Data" },
                    requestUrl
                );

            case 307:
                Console.WriteLine($"HTTP Method Preserved: {method}");
                RedirectRequest(statusCode, requestUrl, "/api/temporary/v2/profile");
                break;

            case 308:
                Console.WriteLine($"HTTP Method Preserved: {method}");
                RedirectRequest(statusCode, requestUrl, "/api/v2/profile");
                break;

            case 400:
                throw new BadRequestException(requestUrl);

            case 401:
                throw new UnauthorizedException(requestUrl);

            case 403:
                throw new ForbiddenException(requestUrl);

            case 404:
                throw new NotFoundException(requestUrl);

            case 405:
                throw new MethodNotAllowedException(requestUrl);

            case 408:
                throw new RequestTimeoutException(requestUrl);

            case 409:
                throw new ConflictException(requestUrl);

            case 422:
                throw new UnprocessableContentException(requestUrl);

            case 429:
                throw new TooManyRequestsException(requestUrl);

            case 500:
                throw new InternalServerErrorException(requestUrl);

            case 501:
                throw new HttpResponseHandler.Exceptions.ServerErrors.NotImplementedException(requestUrl);

            case 502:
                throw new BadGatewayException(requestUrl);

            case 503:
                throw new ServiceUnavailableException(requestUrl);

            case 504:
                throw new GatewayTimeoutException(requestUrl);

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(statusCode),
                    "Unsupported HTTP status code."
                );
        }

        throw new InvalidOperationException("Redirection processing failed.");
    }

    private ApiResponse CreateResponse(
        int statusCode,
        string statusName,
        string message,
        object? data,
        string requestUrl)
    {
        ApiResponse response = new(
            statusCode,
            statusName,
            message,
            data,
            DateTime.Now
        );

        if (statusCode != 304)
            cache[requestUrl] = response;

        return response;
    }

    public void ValidateRequest(bool isValid)
    {
        if (!isValid)
            throw new BadRequestException("/api/register");
    }

    public void AuthenticateUser(bool hasToken)
    {
        if (!hasToken)
            throw new UnauthorizedException("/api/login");
    }

    public void AuthorizeUser(bool isAdmin)
    {
        if (!isAdmin)
            throw new ForbiddenException("/api/admin/dashboard");
    }

    public void FindResource(int resourceId)
    {
        if (resourceId <= 0)
            throw new NotFoundException($"/api/resources/{resourceId}");
    }

    public void RedirectRequest(int statusCode, string requestUrl, string redirectUrl)
    {
        switch (statusCode)
        {
            case 301:
                throw new MovedPermanentlyException(requestUrl, redirectUrl);

            case 302:
                throw new FoundRedirectException(requestUrl, redirectUrl);

            case 303:
                throw new SeeOtherException(requestUrl, redirectUrl);

            case 307:
                throw new TemporaryRedirectException(requestUrl, redirectUrl);

            case 308:
                throw new PermanentRedirectException(requestUrl, redirectUrl);

            default:
                throw new ArgumentOutOfRangeException(nameof(statusCode));
        }
    }

    public void DisplayResponse(ApiResponse response)
    {
        Console.WriteLine("======================================== HTTP RESPONSE");
        Console.WriteLine(response.ToString());
    }

    public void DisplayRequestHistory()
    {
        Console.WriteLine("\n======================================== REQUEST HISTORY");

        if (requestHistory.Count == 0)
        {
            Console.WriteLine("No request history available.");
            return;
        }

        foreach (string request in requestHistory)
        {
            Console.WriteLine(request);
        }
    }

    public (int TotalRequests, int SuccessfulResponses, int RedirectionResponses, int ClientSideErrors, int ServerSideErrors) GetResponseStatistics()
    {
        return (
            totalRequests,
            successfulResponses,
            redirectionResponses,
            clientSideErrors,
            serverSideErrors
        );
    }
}

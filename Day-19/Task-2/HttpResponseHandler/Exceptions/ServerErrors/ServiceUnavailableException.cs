
namespace HttpResponseHandler.Exceptions.ServerErrors;

public class ServiceUnavailableException : ServerErrorException
{
    public ServiceUnavailableException(string requestUrl)
        : base(503, "Service Unavailable", requestUrl,
            "Server is temporarily unavailable due to maintenance or overload.")
    {
    }
}


namespace HttpResponseHandler.Exceptions.ClientErrors;

public class TooManyRequestsException : ClientErrorException
{
    public TooManyRequestsException(string requestUrl)
        : base(429, "Too Many Requests", requestUrl,
            "You have exceeded the maximum allowed request limit. Please try again later.")
    {
    }
}

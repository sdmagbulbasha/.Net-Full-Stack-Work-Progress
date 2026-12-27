
namespace HttpResponseHandler.Exceptions.Redirection;

public class SeeOtherException : RedirectionException
{
    public SeeOtherException(string requestUrl, string redirectUrl)
        : base(303, "See Other", requestUrl, redirectUrl,
            "The response can be found at another resource.")
    {
    }
}

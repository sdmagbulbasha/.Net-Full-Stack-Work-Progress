
namespace HttpResponseHandler.Exceptions.ServerErrors;

public class NotImplementedException : ServerErrorException
{
    public NotImplementedException(string requestUrl)
        : base(501, "Not Implemented", requestUrl,
            "The requested functionality is not supported by the server.")
    {
    }
}


namespace HttpResponseHandler.Exceptions.ClientErrors;

public class ConflictException : ClientErrorException
{
    public ConflictException(string requestUrl)
        : base(409, "Conflict", requestUrl,
            "The requested operation conflicts with an existing resource.")
    {
    }
}

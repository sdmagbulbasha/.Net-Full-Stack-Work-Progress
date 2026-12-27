
namespace HttpResponseHandler.Exceptions.ClientErrors;

public class UnprocessableContentException : ClientErrorException
{
    public UnprocessableContentException(string requestUrl)
        : base(422, "Unprocessable Content", requestUrl,
            "The request format is valid, but one or more field values are invalid.")
    {
    }
}

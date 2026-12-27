
namespace HttpResponseHandler.Exceptions.ServerErrors;

public class InternalServerErrorException : ServerErrorException
{
    public InternalServerErrorException(string requestUrl)
        : base(500, "Internal Server Error", requestUrl,
            "An unexpected error occurred while processing the server request.")
    {
    }
}

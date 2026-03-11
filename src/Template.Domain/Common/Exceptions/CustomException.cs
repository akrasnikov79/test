using System.Net;

namespace Template.Domain.Common.Exceptions;

public class CustomException : Exception
{
    public int? ErrorCode { get; }
    public List<string>? ErrorMessages { get; }

    public HttpStatusCode StatusCode { get; }

    public CustomException(
            string message,
            int errorCode = default,
            List<string>? errors = default,
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError) : base(message)
    {
        ErrorCode = errorCode;
        ErrorMessages = errors;
        StatusCode = statusCode;
    }
}

using System.Net;

namespace CisPay.Sdk.Exceptions;

public class CisPayApiException : CisPayException
{
    public CisPayApiException(
        HttpStatusCode statusCode,
        string message,
        string? detail = null,
        string? responseBody = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        Detail = detail;
        ResponseBody = responseBody;
    }

    public HttpStatusCode StatusCode { get; }

    public string? Detail { get; }

    public string? ResponseBody { get; }
}

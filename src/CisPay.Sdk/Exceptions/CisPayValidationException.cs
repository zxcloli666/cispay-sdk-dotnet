using System.Net;
using CisPay.Sdk.Compatibility;

namespace CisPay.Sdk.Exceptions;

public sealed class CisPayValidationException : CisPayApiException
{
    public CisPayValidationException(
        string message,
        IReadOnlyList<ValidationErrorItem> errors,
        string? responseBody = null)
        : base((HttpStatusCode)422, message, null, responseBody)
    {
        Guard.NotNull(errors);
        Errors = errors;
    }

    public IReadOnlyList<ValidationErrorItem> Errors { get; }
}

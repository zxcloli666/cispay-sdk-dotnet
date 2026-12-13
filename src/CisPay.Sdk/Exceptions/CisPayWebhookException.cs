namespace CisPay.Sdk.Exceptions;

public sealed class CisPayWebhookException : CisPayException
{
    public CisPayWebhookException(string message)
        : base(message)
    {
    }

    public CisPayWebhookException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}

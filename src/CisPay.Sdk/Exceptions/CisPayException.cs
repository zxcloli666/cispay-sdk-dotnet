namespace CisPay.Sdk.Exceptions;

public class CisPayException : Exception
{
    public CisPayException(string message)
        : base(message)
    {
    }

    public CisPayException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}

namespace CisPay.Sdk.Exceptions;

public sealed record ValidationErrorItem(
    IReadOnlyList<string> Location,
    string Message,
    string ErrorType);

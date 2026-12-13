namespace CisPay.Sdk.Transport;

public sealed record CisPayResponseWithHeaders(
    string Content,
    IReadOnlyDictionary<string, IReadOnlyList<string>> Headers);

namespace CisPay.Sdk.Transport;

public interface ICisPayTransport
{
    Task<TResponse> GetAsync<TResponse>(string relativePath, CancellationToken cancellationToken = default);

    Task<TResponse> PostAsync<TRequest, TResponse>(
        string relativePath,
        TRequest request,
        CancellationToken cancellationToken = default);

    Task<TResponse> PostAsync<TResponse>(string relativePath, CancellationToken cancellationToken = default);

    Task<TResponse> PatchAsync<TRequest, TResponse>(
        string relativePath,
        TRequest request,
        CancellationToken cancellationToken = default);

    Task<CisPayResponseWithHeaders> GetRawAsync(string relativePath, CancellationToken cancellationToken = default);
}

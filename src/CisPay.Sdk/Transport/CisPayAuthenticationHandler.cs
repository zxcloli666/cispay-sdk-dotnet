using System.Net.Http;
using CisPay.Sdk.Compatibility;
using CisPay.Sdk.Configuration;
using Microsoft.Extensions.Options;

namespace CisPay.Sdk.Transport;

public sealed class CisPayAuthenticationHandler : DelegatingHandler
{
    private readonly CisPayOptions _options;

    public CisPayAuthenticationHandler(IOptions<CisPayOptions> options)
    {
        Guard.NotNull(options);
        _options = options.Value;
        CisPayOptionsValidator.ValidateOrThrow(_options);
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        Guard.NotNull(request);

        if (!request.Headers.Contains("X-Shop-ID"))
        {
            request.Headers.TryAddWithoutValidation("X-Shop-ID", _options.ShopId.ToString("D"));
        }

        if (!request.Headers.Contains("X-Api-Key"))
        {
            request.Headers.TryAddWithoutValidation("X-Api-Key", _options.ApiKey);
        }

        return base.SendAsync(request, cancellationToken);
    }
}

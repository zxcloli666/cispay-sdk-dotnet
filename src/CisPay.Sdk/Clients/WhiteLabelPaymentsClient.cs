using System.Globalization;
using CisPay.Sdk.Compatibility;
using CisPay.Sdk.Models.WhiteLabel;
using CisPay.Sdk.Transport;

namespace CisPay.Sdk.Clients;

public sealed class WhiteLabelPaymentsClient : IWhiteLabelPaymentsClient
{
    private readonly ICisPayTransport _transport;

    public WhiteLabelPaymentsClient(ICisPayTransport transport)
    {
        Guard.NotNull(transport);
        _transport = transport;
    }

    public Task<DirectSbpPaymentResponse> CreateDirectSbpPaymentAsync(
        DirectSbpPaymentCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNull(request);
        return _transport.PostAsync<DirectSbpPaymentCreateRequest, DirectSbpPaymentResponse>(
            "payments/sbp-direct",
            request,
            cancellationToken);
    }

    public async Task<CardDirectBundleResponse> GetCardDirectBundleAsync(CancellationToken cancellationToken = default)
    {
        var raw = await _transport.GetRawAsync("payments/card-direct/bundle", cancellationToken).ConfigureAwait(false);

        var bundleVersion = TryGetHeaderValue(raw.Headers, "X-Bundle-Version");
        var releasedAtRaw = TryGetHeaderValue(raw.Headers, "X-Bundle-Released-At");
        long? releasedAt = long.TryParse(
            releasedAtRaw,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var parsedReleasedAt)
            ? parsedReleasedAt
            : null;
        var expires = TryGetHeaderValue(raw.Headers, "X-Bundle-Expires");

        return new CardDirectBundleResponse
        {
            ScriptContent = raw.Content,
            BundleVersion = bundleVersion,
            ReleasedAt = releasedAt,
            Expires = expires
        };
    }

    public Task<BundleVersionResponse> GetCardDirectBundleVersionAsync(CancellationToken cancellationToken = default)
    {
        return _transport.GetAsync<BundleVersionResponse>("payments/card-direct/bundle/version", cancellationToken);
    }

    public Task<CardDirectPaymentResponse> CreateCardDirectPaymentAsync(
        CardDirectPaymentRequest request,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNull(request);
        return _transport.PostAsync<CardDirectPaymentRequest, CardDirectPaymentResponse>(
            "payments/card-direct",
            request,
            cancellationToken);
    }

    public Task<PaymentPayResponse> CompleteCardDirect3DsAsync(
        Guid transactionId,
        Complete3DsRequest request,
        CancellationToken cancellationToken = default)
    {
        if (transactionId == Guid.Empty)
        {
            throw new ArgumentException("Transaction ID cannot be empty.", nameof(transactionId));
        }

        Guard.NotNull(request);
        var path = $"payments/card-direct/{Uri.EscapeDataString(transactionId.ToString("D"))}/complete-3ds";
        return _transport.PostAsync<Complete3DsRequest, PaymentPayResponse>(path, request, cancellationToken);
    }

    private static string? TryGetHeaderValue(
        IReadOnlyDictionary<string, IReadOnlyList<string>> headers,
        string headerName)
    {
        if (headers.TryGetValue(headerName, out var values) &&
            values.Count > 0 &&
            !string.IsNullOrEmpty(values[0]))
        {
            return values[0];
        }

        foreach (var pair in headers)
        {
            if (string.Equals(pair.Key, headerName, StringComparison.OrdinalIgnoreCase) &&
                pair.Value.Count > 0 &&
                !string.IsNullOrEmpty(pair.Value[0]))
            {
                return pair.Value[0];
            }
        }

        return null;
    }
}

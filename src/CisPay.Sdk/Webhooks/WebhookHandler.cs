using CisPay.Sdk.Compatibility;
using CisPay.Sdk.Exceptions;
using CisPay.Sdk.Models.Webhooks;

namespace CisPay.Sdk.Webhooks;

public sealed class WebhookHandler : IWebhookHandler
{
    private readonly IWebhookSignatureVerifier _verifier;
    private readonly IWebhookParser _parser;

    public WebhookHandler(IWebhookSignatureVerifier verifier, IWebhookParser parser)
    {
        Guard.NotNull(verifier);
        Guard.NotNull(parser);

        _verifier = verifier;
        _parser = parser;
    }

    public bool VerifySignature(ReadOnlySpan<byte> rawBody, string? signatureHeader)
    {
        return _verifier.VerifySignature(rawBody, signatureHeader);
    }

    public bool VerifySignature(string rawBody, string? signatureHeader)
    {
        return _verifier.VerifySignature(rawBody, signatureHeader);
    }

    public CisPayWebhookEvent Parse(ReadOnlySpan<byte> rawBody, string? eventHeader = null)
    {
        return _parser.Parse(rawBody, eventHeader);
    }

    public CisPayWebhookEvent Parse(string rawBody, string? eventHeader = null)
    {
        return _parser.Parse(rawBody, eventHeader);
    }

    public CisPayWebhookEvent VerifyAndParse(
        ReadOnlySpan<byte> rawBody,
        string? signatureHeader,
        string? eventHeader = null)
    {
        if (!_verifier.VerifySignature(rawBody, signatureHeader))
        {
            throw new CisPayWebhookException("Webhook signature verification failed.");
        }

        return _parser.Parse(rawBody, eventHeader);
    }

    public CisPayWebhookEvent VerifyAndParse(
        string rawBody,
        string? signatureHeader,
        string? eventHeader = null)
    {
        Guard.NotNull(rawBody);

        if (!_verifier.VerifySignature(rawBody, signatureHeader))
        {
            throw new CisPayWebhookException("Webhook signature verification failed.");
        }

        return _parser.Parse(rawBody, eventHeader);
    }
}

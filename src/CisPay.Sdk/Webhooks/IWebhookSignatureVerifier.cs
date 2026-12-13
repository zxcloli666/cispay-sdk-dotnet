namespace CisPay.Sdk.Webhooks;

public interface IWebhookSignatureVerifier
{
    bool VerifySignature(ReadOnlySpan<byte> rawBody, string? signatureHeader);

    bool VerifySignature(string rawBody, string? signatureHeader);
}

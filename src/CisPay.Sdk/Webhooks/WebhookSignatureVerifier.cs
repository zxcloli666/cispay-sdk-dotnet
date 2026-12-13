using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using CisPay.Sdk.Compatibility;
using CisPay.Sdk.Configuration;
using Microsoft.Extensions.Options;

namespace CisPay.Sdk.Webhooks;

public sealed class WebhookSignatureVerifier : IWebhookSignatureVerifier
{
    private const int Sha256DigestLength = 32;
    private const int HexSignatureLength = Sha256DigestLength * 2;
    private readonly byte[] _keyBytes;

    public WebhookSignatureVerifier(string apiKey)
    {
        Guard.NotNullOrWhiteSpace(apiKey);
        _keyBytes = Encoding.UTF8.GetBytes(apiKey);
    }

    public WebhookSignatureVerifier(IOptions<CisPayOptions> options)
        : this(ExtractApiKey(options))
    {
    }

    public bool VerifySignature(ReadOnlySpan<byte> rawBody, string? signatureHeader)
    {
        if (signatureHeader is null || signatureHeader.Length != HexSignatureLength)
        {
            return false;
        }

        Span<byte> providedHash = stackalloc byte[Sha256DigestLength];
        if (!TryDecodeHex(signatureHeader, providedHash))
        {
            return false;
        }

        return ComputeAndCompareHash(rawBody, providedHash);
    }

    public bool VerifySignature(string rawBody, string? signatureHeader)
    {
        Guard.NotNull(rawBody);

        if (signatureHeader is null || signatureHeader.Length != HexSignatureLength)
        {
            return false;
        }

        var bodyBytes = Encoding.UTF8.GetBytes(rawBody);
        return VerifySignature(bodyBytes.AsSpan(), signatureHeader);
    }

    private static string ExtractApiKey(IOptions<CisPayOptions> options)
    {
        Guard.NotNull(options);
        Guard.NotNull(options.Value);
        return options.Value.ApiKey;
    }

    private static bool TryDecodeHex(string hex, Span<byte> destination)
    {
        for (var i = 0; i < destination.Length; i++)
        {
            var high = ParseHexNibble(hex[i * 2]);
            var low = ParseHexNibble(hex[i * 2 + 1]);
            if (high < 0 || low < 0)
            {
                return false;
            }

            destination[i] = (byte)((high << 4) | low);
        }

        return true;
    }

    private static int ParseHexNibble(char c)
    {
        if (c is >= '0' and <= '9')
        {
            return c - '0';
        }

        if (c is >= 'a' and <= 'f')
        {
            return c - 'a' + 10;
        }

        if (c is >= 'A' and <= 'F')
        {
            return c - 'A' + 10;
        }

        return -1;
    }

    private bool ComputeAndCompareHash(ReadOnlySpan<byte> rawBody, ReadOnlySpan<byte> providedHash)
    {
#if NET8_0_OR_GREATER
        Span<byte> computedHash = stackalloc byte[Sha256DigestLength];
        HMACSHA256.HashData(_keyBytes, rawBody, computedHash);
        return CryptographicOperations.FixedTimeEquals(computedHash, providedHash);
#else
        using var hmac = new HMACSHA256(_keyBytes);
        var computedHash = hmac.ComputeHash(rawBody.ToArray());
        return FixedTimeEquals(computedHash, providedHash);
#endif
    }

#if !NET8_0_OR_GREATER
    private static bool FixedTimeEquals(ReadOnlySpan<byte> left, ReadOnlySpan<byte> right)
    {
#if NETSTANDARD2_1_OR_GREATER
        return CryptographicOperations.FixedTimeEquals(left, right);
#else
        return FixedTimeEqualsFallback(left, right);
#endif
    }
#endif

#if NETFRAMEWORK
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private static bool FixedTimeEqualsFallback(ReadOnlySpan<byte> left, ReadOnlySpan<byte> right)
    {
        if (left.Length != right.Length)
        {
            return false;
        }

        var diff = 0;
        for (var i = 0; i < left.Length; i++)
        {
            diff |= left[i] ^ right[i];
        }

        return diff == 0;
    }
#endif
}

using CisPay.Sdk.Compatibility;
using Microsoft.Extensions.Options;

namespace CisPay.Sdk.Configuration;

public sealed class CisPayOptionsValidator : IValidateOptions<CisPayOptions>
{
    public ValidateOptionsResult Validate(string? name, CisPayOptions options)
    {
        if (options is null)
        {
            return ValidateOptionsResult.Fail("CisPayOptions cannot be null.");
        }

        var errors = CollectErrors(options);
        return errors.Count > 0
            ? ValidateOptionsResult.Fail(errors)
            : ValidateOptionsResult.Success;
    }

    public static void ValidateOrThrow(CisPayOptions options)
    {
        Guard.NotNull(options);

        var errors = CollectErrors(options);
        if (errors.Count > 0)
        {
            throw new ArgumentException(string.Join(" ", errors), nameof(options));
        }
    }

    private static List<string> CollectErrors(CisPayOptions options)
    {
        var errors = new List<string>();

        if (!IsValidHttpUri(options.BaseUrl))
        {
            errors.Add("CisPayOptions.BaseUrl must be an absolute HTTP or HTTPS URI.");
        }

        if (options.ShopId == Guid.Empty)
        {
            errors.Add("CisPayOptions.ShopId must be a non-empty GUID.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            errors.Add("CisPayOptions.ApiKey must not be null or whitespace.");
        }

        if (options.Timeout <= TimeSpan.Zero)
        {
            errors.Add("CisPayOptions.Timeout must be greater than TimeSpan.Zero.");
        }

        return errors;
    }

    private static bool IsValidHttpUri(Uri? uri)
    {
        if (uri is null || !uri.IsAbsoluteUri)
        {
            return false;
        }

        return string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
            || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
    }
}

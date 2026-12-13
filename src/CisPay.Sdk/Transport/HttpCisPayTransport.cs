using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CisPay.Sdk.Compatibility;
using CisPay.Sdk.Configuration;
using CisPay.Sdk.Exceptions;
using CisPay.Sdk.Serialization;
using Microsoft.Extensions.Options;

namespace CisPay.Sdk.Transport;

public sealed class HttpCisPayTransport : ICisPayTransport
{
    private static readonly HttpMethod PatchMethod = new("PATCH");
    private readonly HttpClient _httpClient;
    private readonly CisPayOptions _options;
    private readonly Uri _baseUri;

    public HttpCisPayTransport(HttpClient httpClient, IOptions<CisPayOptions> options)
        : this(httpClient, (options ?? throw new ArgumentNullException(nameof(options))).Value)
    {
    }

    public HttpCisPayTransport(HttpClient httpClient, CisPayOptions options)
    {
        Guard.NotNull(httpClient);
        CisPayOptionsValidator.ValidateOrThrow(options);

        _httpClient = httpClient;
        _options = options;
        _baseUri = EnsureTrailingSlash(options.BaseUrl);
    }

    public Task<TResponse> GetAsync<TResponse>(string relativePath, CancellationToken cancellationToken = default)
    {
        return SendJsonAsync<TResponse>(HttpMethod.Get, relativePath, null, cancellationToken);
    }

    public Task<TResponse> PostAsync<TRequest, TResponse>(
        string relativePath,
        TRequest request,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNull(request);
        return SendJsonAsync<TResponse>(HttpMethod.Post, relativePath, CreateJsonContent(request), cancellationToken);
    }

    public Task<TResponse> PostAsync<TResponse>(string relativePath, CancellationToken cancellationToken = default)
    {
        return SendJsonAsync<TResponse>(HttpMethod.Post, relativePath, null, cancellationToken);
    }

    public Task<TResponse> PatchAsync<TRequest, TResponse>(
        string relativePath,
        TRequest request,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNull(request);
        return SendJsonAsync<TResponse>(PatchMethod, relativePath, CreateJsonContent(request), cancellationToken);
    }

    public async Task<CisPayResponseWithHeaders> GetRawAsync(
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, relativePath, null);
        var (statusCode, isSuccess, body, headers) = await ExecuteAsync(
            request,
            relativePath,
            includeHeaders: true,
            cancellationToken).ConfigureAwait(false);

        if (!isSuccess)
        {
            throw ApiErrorParser.Parse(statusCode, body);
        }

        return new CisPayResponseWithHeaders(body, headers!);
    }

    private async Task<TResponse> SendJsonAsync<TResponse>(
        HttpMethod method,
        string relativePath,
        HttpContent? content,
        CancellationToken cancellationToken)
    {
        using var request = CreateRequest(method, relativePath, content);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var (statusCode, isSuccess, body, _) = await ExecuteAsync(
            request,
            relativePath,
            includeHeaders: false,
            cancellationToken).ConfigureAwait(false);

        if (!isSuccess)
        {
            throw ApiErrorParser.Parse(statusCode, body);
        }

        return DeserializeResponse<TResponse>(statusCode, body);
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string relativePath, HttpContent? content)
    {
        Guard.NotNullOrWhiteSpace(relativePath);

        var request = new HttpRequestMessage(method, BuildRequestUri(relativePath))
        {
            Content = content
        };

        if (!request.Headers.Contains("X-Shop-ID"))
        {
            request.Headers.TryAddWithoutValidation("X-Shop-ID", _options.ShopId.ToString("D"));
        }

        if (!request.Headers.Contains("X-Api-Key"))
        {
            request.Headers.TryAddWithoutValidation("X-Api-Key", _options.ApiKey);
        }

        return request;
    }

    private async Task<(HttpStatusCode StatusCode, bool IsSuccess, string Body, IReadOnlyDictionary<string, IReadOnlyList<string>>? Headers)> ExecuteAsync(
        HttpRequestMessage request,
        string relativePath,
        bool includeHeaders,
        CancellationToken cancellationToken)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(_options.Timeout);

        try
        {
            using var response = await _httpClient.SendAsync(request, timeoutCts.Token).ConfigureAwait(false);
            var body = await ReadContentAsStringAsync(response.Content, timeoutCts.Token).ConfigureAwait(false);
            var headers = includeHeaders ? ExtractHeaders(response) : null;
            return (response.StatusCode, response.IsSuccessStatusCode, body, headers);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException ex)
        {
            throw new CisPayException($"Request to '{relativePath}' timed out after {_options.Timeout}.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new CisPayException($"HTTP request to '{relativePath}' failed.", ex);
        }
    }

    private static HttpContent CreateJsonContent<TRequest>(TRequest request)
    {
        var json = JsonSerializer.Serialize(request, CisPayJsonOptions.Default);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private static TResponse DeserializeResponse<TResponse>(HttpStatusCode statusCode, string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new CisPayApiException(
                statusCode,
                "cisPAY API returned an empty response body.",
                null,
                body);
        }

        try
        {
            var result = JsonSerializer.Deserialize<TResponse>(body, CisPayJsonOptions.Default);
            if (result is null)
            {
                throw new CisPayApiException(
                    statusCode,
                    "cisPAY API returned a null JSON payload.",
                    null,
                    body);
            }

            return result;
        }
        catch (JsonException ex)
        {
            throw new CisPayApiException(
                statusCode,
                "Failed to deserialize cisPAY API response.",
                null,
                body,
                ex);
        }
    }

    private static IReadOnlyDictionary<string, IReadOnlyList<string>> ExtractHeaders(HttpResponseMessage response)
    {
        var headers = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);
        AddHeaders(headers, response.Headers);
        AddHeaders(headers, response.Content.Headers);
        return headers;
    }

    private static void AddHeaders(
        Dictionary<string, IReadOnlyList<string>> target,
        HttpHeaders source)
    {
        foreach (var header in source)
        {
            if (target.TryGetValue(header.Key, out var existing))
            {
                var combined = new List<string>(existing);
                combined.AddRange(header.Value);
                target[header.Key] = combined;
            }
            else
            {
                target[header.Key] = header.Value.ToArray();
            }
        }
    }

    private Uri BuildRequestUri(string relativePath)
    {
        var trimmed = relativePath.TrimStart('/');
        return new Uri(_baseUri, trimmed);
    }

    private static async Task<string> ReadContentAsStringAsync(
        HttpContent content,
        CancellationToken cancellationToken)
    {
#if NET8_0_OR_GREATER
        return await content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#else
        cancellationToken.ThrowIfCancellationRequested();
        var readTask = content.ReadAsStringAsync();
        if (readTask.IsCompleted || !cancellationToken.CanBeCanceled)
        {
            return await readTask.ConfigureAwait(false);
        }

        var cancelTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        using (cancellationToken.Register(static state => ((TaskCompletionSource<bool>)state!).TrySetResult(true), cancelTcs))
        {
            var completed = await Task.WhenAny(readTask, cancelTcs.Task).ConfigureAwait(false);
            if (completed != readTask)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }
        }

        return await readTask.ConfigureAwait(false);
#endif
    }

    private static Uri EnsureTrailingSlash(Uri baseUri)
    {
        var raw = baseUri.AbsoluteUri;
        return raw.EndsWith("/", StringComparison.Ordinal) ? baseUri : new Uri(raw + "/", UriKind.Absolute);
    }
}

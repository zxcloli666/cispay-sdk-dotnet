using System.Net;
using System.Security.Cryptography;
using System.Text;
using CisPay.Sdk.Configuration;

namespace CisPay.Sdk.UnitTests;

internal sealed record CapturedHttpRequest(
    HttpMethod Method,
    Uri? RequestUri,
    IReadOnlyDictionary<string, IReadOnlyList<string>> Headers,
    string? Body,
    bool HasContent);

internal sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly Queue<Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>> _responders = new();

    public List<CapturedHttpRequest> Requests { get; } = [];

    public bool IsDisposed { get; private set; }

    public void EnqueueJson(HttpStatusCode statusCode, string json)
    {
        _responders.Enqueue((_, _) =>
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        });
    }

    public void EnqueueText(HttpStatusCode statusCode, string content, string mediaType = "text/plain")
    {
        _responders.Enqueue((_, _) =>
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content, Encoding.UTF8, mediaType)
            };
            return Task.FromResult(response);
        });
    }

    public void EnqueueResponse(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
    {
        _responders.Enqueue(responder);
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        var headers = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in request.Headers)
        {
            headers[header.Key] = header.Value.ToArray();
        }

        string? body = null;
        var hasContent = request.Content is not null;
        if (request.Content is not null)
        {
            body = await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        }

        Requests.Add(new CapturedHttpRequest(request.Method, request.RequestUri, headers, body, hasContent));

        if (_responders.Count == 0)
        {
            throw new InvalidOperationException("No queued HTTP response in StubHttpMessageHandler.");
        }

        var responder = _responders.Dequeue();
        return await responder(request, cancellationToken).ConfigureAwait(false);
    }

    protected override void Dispose(bool disposing)
    {
        IsDisposed = true;
        base.Dispose(disposing);
    }
}

internal static class TestFactory
{
    public static readonly Guid DefaultShopId = Guid.Parse("01960000-0000-7000-8000-000000000001");
    public const string DefaultApiKey = "cis_sec_test_key_0123456789abcdef";

    public static CisPayOptions CreateOptions(string? baseUrl = null, TimeSpan? timeout = null)
    {
        return new CisPayOptions
        {
            BaseUrl = new Uri(baseUrl ?? CisPayOptions.DefaultBaseUrl, UriKind.Absolute),
            ShopId = DefaultShopId,
            ApiKey = DefaultApiKey,
            Timeout = timeout ?? TimeSpan.FromSeconds(10)
        };
    }

    public static CisPayClient CreateClient(
        StubHttpMessageHandler handler,
        string? baseUrl = null,
        TimeSpan? timeout = null)
    {
        var httpClient = new HttpClient(handler, disposeHandler: false);
        return new CisPayClient(httpClient, CreateOptions(baseUrl, timeout));
    }

    public static string ComputeHmacHex(string apiKey, string body)
    {
        var keyBytes = Encoding.UTF8.GetBytes(apiKey);
        var bodyBytes = Encoding.UTF8.GetBytes(body);
        var hash = HMACSHA256.HashData(keyBytes, bodyBytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}

# CisPay.Sdk

Асинхронная C# библиотека для работы с платежным API [cisPAY](https://cispay.app/developers).

Поддерживаемые таргеты:
- .NET 8 (`net8.0`)
- .NET Standard 2.1 (`netstandard2.1`)
- .NET Framework 4.8.1 (`net481`)

## Что поддерживается

- Платежи (`IPaymentsClient`): создание платежа, проверка статуса по ID или `order_id`, возврат средств, список транзакций, баланс, конвертации, выплаты и возможности магазина.
- White-Label платежи (`IWhiteLabelPaymentsClient`): прямой СБП, карточный direct-флоу, получение JS-бандла, его версии и завершение 3DS.
- Обменник (`IExchangePaymentsClient`): обычные и прямые платежи через `/exchange/payments`.
- Подписки и рекуррентные платежи (`ISubscriptionsClient`): создание, список, детальная карточка с историей списаний, изменение параметров и отмена.
- Вебхуки (`IWebhookHandler`): проверка HMAC-SHA256 подписи из заголовка `X-Signature` и разбор событий платежей и подписок с проверкой `X-CISPay-Event`.
- DI и `IHttpClientFactory`: готовые расширения `AddCisPayClient(...)` для `IServiceCollection`.

## Быстрый старт

### Прямое создание клиента

```csharp
using CisPay.Sdk;
using CisPay.Sdk.Configuration;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Payments;

var options = new CisPayOptions
{
    ShopId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    ApiKey = "cis_sec_your_api_key",
    Timeout = TimeSpan.FromSeconds(30)
};

using var client = new CisPayClient(options);

var payment = await client.Payments.CreatePaymentAsync(new PaymentCreateRequest
{
    Amount = 10000,
    Currency = "RUB",
    OrderId = "order-1001",
    PaymentMethod = PaymentMethod.Sbp,
    Description = "Оплата заказа #1001"
});

Console.WriteLine(payment.PaymentUrl);
```

Если в проекте уже есть свой `HttpClient`, передайте его в `new CisPayClient(httpClient, options)`. В этом случае клиент не будет освобождать внешний `HttpClient` при вызове `Dispose()`.

### Подключение через DI (ASP.NET Core / Generic Host)

```csharp
using CisPay.Sdk.DependencyInjection;

builder.Services.AddCisPayClient(options =>
{
    options.ShopId = Guid.Parse("00000000-0000-0000-0000-000000000000");
    options.ApiKey = "cis_sec_your_api_key";
});
```

Или через конфигурацию (`appsettings.json`):

```json
{
  "CisPay": {
    "BaseUrl": "https://api.cispay.app",
    "ShopId": "00000000-0000-0000-0000-000000000000",
    "ApiKey": "cis_sec_your_api_key",
    "Timeout": "00:00:30"
  }
}
```

```csharp
builder.Services.AddCisPayClient(builder.Configuration.GetSection("CisPay"));
```

После регистрации в контейнере доступны фасад `ICisPayClient` и отдельные клиенты `IPaymentsClient`, `IWhiteLabelPaymentsClient`, `IExchangePaymentsClient`, `ISubscriptionsClient` и `IWebhookHandler`.

## Подписки и рекуррентные списания

```csharp
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Subscriptions;

var subscription = await client.Subscriptions.CreateSubscriptionAsync(new SubscriptionCreateRequest
{
    Amount = 49900,
    Currency = "RUB",
    IntervalDays = 30,
    PaymentMethod = PaymentMethod.Card,
    CustomerId = "user-42",
    SubscriptionPurpose = "Подписка Pro на 30 дней"
});

await client.Subscriptions.UpdateSubscriptionAsync(subscription.Id, new SubscriptionUpdateRequest
{
    Amount = 59900,
    IntervalDays = 30
});

await client.Subscriptions.CancelSubscriptionAsync(subscription.Id);
```

## Обработка вебхуков

Передавайте в `VerifyAndParse` исходное тело HTTP-запроса (до десериализации или переформатирования JSON) и заголовок `X-Signature`. Для событий подписок можно дополнительно передать заголовок `X-CISPay-Event`.

```csharp
using CisPay.Sdk.Models.Webhooks;

var webhookEvent = client.Webhooks.VerifyAndParse(
    rawBodyBytes,
    signatureHeader: request.Headers["X-Signature"],
    eventHeader: request.Headers["X-CISPay-Event"]);

if (webhookEvent.Kind == WebhookEventKind.Payment && webhookEvent.Payment is not null)
{
    Console.WriteLine($"Платеж {webhookEvent.Payment.OrderId}: {webhookEvent.Payment.Status}");
}
else if (webhookEvent.Kind == WebhookEventKind.Subscription && webhookEvent.Subscription is not null)
{
    Console.WriteLine($"Подписка {webhookEvent.Subscription.Id}: {webhookEvent.Subscription.Event}");
}
```

При неверной подписи или сломанном JSON выбрасывается `CisPayWebhookException`.

## Обработка ошибок

Все исключения SDK наследуются от `CisPayException`:
- `CisPayValidationException`: ошибки валидации API (HTTP 422), подробности по полям лежат в `Errors`.
- `CisPayApiException`: остальные ошибки API (HTTP 400, 401, 403, 404, 5xx) со свойствами `StatusCode`, `Detail` и `ResponseBody`.
- `CisPayWebhookException`: ошибка проверки подписи или разбора тела вебхука.

## Структура проекта

- `src/CisPay.Sdk/Clients`: клиенты по разделам API.
- `src/CisPay.Sdk/Compatibility`: совместимость с `netstandard2.1` и `net481`.
- `src/CisPay.Sdk/Configuration`: настройки `CisPayOptions` и их валидация.
- `src/CisPay.Sdk/DependencyInjection`: регистрация сервисов в `IServiceCollection`.
- `src/CisPay.Sdk/Exceptions`: иерархия исключений SDK.
- `src/CisPay.Sdk/Models`: модели запросов, ответов и вебхуков.
- `src/CisPay.Sdk/Serialization`: настройки `System.Text.Json` и конвертеры enum.
- `src/CisPay.Sdk/Transport`: HTTP-транспорт, авторизация и разбор ошибок API.
- `src/CisPay.Sdk/Webhooks`: проверка подписи и парсинг вебхуков.
- `tests/CisPay.Sdk.UnitTests`: юнит- и контрактные тесты.
- `tests/CisPay.Sdk.IntegrationTests`: интеграционные тесты с песочницей.

## Сборка и тесты

Локально через .NET 8 SDK:

```bash
dotnet build CisPay.sln -c Release
dotnet test tests/CisPay.Sdk.UnitTests/CisPay.Sdk.UnitTests.csproj -c Release
```

Через Podman (без установки .NET на хост):

```bash
podman run --rm -v "$(pwd):/src" -w /src mcr.microsoft.com/dotnet/sdk:8.0 \
  dotnet build CisPay.sln -c Release

podman run --rm -v "$(pwd):/src" -w /src mcr.microsoft.com/dotnet/sdk:8.0 \
  dotnet test tests/CisPay.Sdk.UnitTests/CisPay.Sdk.UnitTests.csproj -c Release
```

Запуск интеграционных тестов с песочницей:

```bash
podman run --rm -v "$(pwd):/src" -w /src \
  -e CISPAY_SHOP_ID="your-shop-id" \
  -e CISPAY_API_KEY="your-api-key" \
  mcr.microsoft.com/dotnet/sdk:8.0 \
  dotnet test tests/CisPay.Sdk.IntegrationTests/CisPay.Sdk.IntegrationTests.csproj -c Release
```

Официальная документация API: https://cispay.app/developers

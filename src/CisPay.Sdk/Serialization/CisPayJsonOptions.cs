using System.Text.Json;
using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Serialization;

public static class CisPayJsonOptions
{
    public static JsonSerializerOptions Default { get; } = CreateReadOnly();

    public static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

        RegisterEnumConverters(options);
        return options;
    }

    private static JsonSerializerOptions CreateReadOnly()
    {
        var options = Create();
        options.MakeReadOnly(populateMissingResolver: true);
        return options;
    }

    private static void RegisterEnumConverters(JsonSerializerOptions options)
    {
        options.Converters.Add(new CisPayEnumConverter<PaymentMethod>(
            new Dictionary<PaymentMethod, string>
            {
                [PaymentMethod.Card] = "CARD",
                [PaymentMethod.Sbp] = "SBP",
                [PaymentMethod.Crypto] = "CRYPTO"
            }));

        options.Converters.Add(new CisPayEnumConverter<PublicTransactionStatus>(
            new Dictionary<PublicTransactionStatus, string>
            {
                [PublicTransactionStatus.Pending] = "PENDING",
                [PublicTransactionStatus.Paid] = "PAID",
                [PublicTransactionStatus.Failed] = "FAILED",
                [PublicTransactionStatus.Expired] = "EXPIRED",
                [PublicTransactionStatus.Refunded] = "REFUNDED"
            }));

        options.Converters.Add(new CisPayEnumConverter<SubscriptionStatus>(
            new Dictionary<SubscriptionStatus, string>
            {
                [SubscriptionStatus.Pending] = "PENDING",
                [SubscriptionStatus.Active] = "ACTIVE",
                [SubscriptionStatus.Paused] = "PAUSED",
                [SubscriptionStatus.Cancelled] = "CANCELLED",
                [SubscriptionStatus.Failed] = "FAILED"
            }));

        options.Converters.Add(new CisPayEnumConverter<PayoutMethod>(
            new Dictionary<PayoutMethod, string>
            {
                [PayoutMethod.Crypto] = "CRYPTO",
                [PayoutMethod.Card] = "CARD"
            }));

        options.Converters.Add(new CisPayEnumConverter<PayoutNetwork>(
            new Dictionary<PayoutNetwork, string>
            {
                [PayoutNetwork.Ton] = "TON",
                [PayoutNetwork.Trc20] = "TRC20",
                [PayoutNetwork.Bep20] = "BEP20",
                [PayoutNetwork.Card] = "CARD"
            }));

        options.Converters.Add(new CisPayEnumConverter<PayoutStatus>(
            new Dictionary<PayoutStatus, string>
            {
                [PayoutStatus.AwaitingConfirm] = "AWAITING_CONFIRM",
                [PayoutStatus.Pending] = "PENDING",
                [PayoutStatus.Processing] = "PROCESSING",
                [PayoutStatus.Success] = "SUCCESS",
                [PayoutStatus.Failed] = "FAILED"
            }));

        options.Converters.Add(new CisPayEnumConverter<CardPayStepStatus>(
            new Dictionary<CardPayStepStatus, string>
            {
                [CardPayStepStatus.Success] = "SUCCESS",
                [CardPayStepStatus.ThreeDsV1] = "3DS_V1",
                [CardPayStepStatus.ThreeDsV2Method] = "3DS_V2_METHOD",
                [CardPayStepStatus.ThreeDsV2Challenge] = "3DS_V2_CHALLENGE",
                [CardPayStepStatus.Pending] = "PENDING",
                [CardPayStepStatus.Error] = "ERROR"
            }));
    }
}

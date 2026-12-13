namespace CisPay.Sdk.Models.Common;

public enum CardPayStepStatus
{
    Success,
    ThreeDsV1,
    ThreeDsV2Method,
    ThreeDsV2Challenge,
    Pending,
    Error
}

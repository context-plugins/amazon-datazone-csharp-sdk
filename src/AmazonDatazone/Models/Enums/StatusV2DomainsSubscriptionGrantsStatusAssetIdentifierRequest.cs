using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status to be updated as part of the UpdateSubscriptionGrantStatus action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest>))]
public sealed class StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest : OpenStringEnum<StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest>
{
    private StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest(string value) : base(value)
    {
    }

    public static readonly StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest GrantPending = new(
        "GRANT_PENDING");

    public static readonly StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest RevokePending = new(
        "REVOKE_PENDING");

    public static readonly StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest GrantInProgress = new(
        "GRANT_IN_PROGRESS");

    public static readonly StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest RevokeInProgress = new(
        "REVOKE_IN_PROGRESS");

    public static readonly StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest Granted = new("GRANTED");

    public static readonly StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest Revoked = new("REVOKED");

    public static readonly StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest GrantFailed = new(
        "GRANT_FAILED");

    public static readonly StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest RevokeFailed = new(
        "REVOKE_FAILED");

    public TResult Match<TResult>(Func<TResult> onGrantPending,
        Func<TResult> onRevokePending,
        Func<TResult> onGrantInProgress,
        Func<TResult> onRevokeInProgress,
        Func<TResult> onGranted,
        Func<TResult> onRevoked,
        Func<TResult> onGrantFailed,
        Func<TResult> onRevokeFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GrantPending => onGrantPending(),
            _ when this == RevokePending => onRevokePending(),
            _ when this == GrantInProgress => onGrantInProgress(),
            _ when this == RevokeInProgress => onRevokeInProgress(),
            _ when this == Granted => onGranted(),
            _ when this == Revoked => onRevoked(),
            _ when this == GrantFailed => onGrantFailed(),
            _ when this == RevokeFailed => onRevokeFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onGrantPending,
        Action onRevokePending,
        Action onGrantInProgress,
        Action onRevokeInProgress,
        Action onGranted,
        Action onRevoked,
        Action onGrantFailed,
        Action onRevokeFailed,
        Action<string> otherwise)
    {
        if (this == GrantPending) onGrantPending();
        else if (this == RevokePending) onRevokePending();
        else if (this == GrantInProgress) onGrantInProgress();
        else if (this == RevokeInProgress) onRevokeInProgress();
        else if (this == Granted) onGranted();
        else if (this == Revoked) onRevoked();
        else if (this == GrantFailed) onGrantFailed();
        else if (this == RevokeFailed) onRevokeFailed();
        else otherwise(Value);
    }
}

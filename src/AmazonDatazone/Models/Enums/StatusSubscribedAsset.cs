using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the asset for which the subscription grant is created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSubscribedAsset>))]
public sealed class StatusSubscribedAsset : OpenStringEnum<StatusSubscribedAsset>
{
    private StatusSubscribedAsset(string value) : base(value)
    {
    }

    public static readonly StatusSubscribedAsset GrantPending = new("GRANT_PENDING");

    public static readonly StatusSubscribedAsset RevokePending = new("REVOKE_PENDING");

    public static readonly StatusSubscribedAsset GrantInProgress = new("GRANT_IN_PROGRESS");

    public static readonly StatusSubscribedAsset RevokeInProgress = new("REVOKE_IN_PROGRESS");

    public static readonly StatusSubscribedAsset Granted = new("GRANTED");

    public static readonly StatusSubscribedAsset Revoked = new("REVOKED");

    public static readonly StatusSubscribedAsset GrantFailed = new("GRANT_FAILED");

    public static readonly StatusSubscribedAsset RevokeFailed = new("REVOKE_FAILED");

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

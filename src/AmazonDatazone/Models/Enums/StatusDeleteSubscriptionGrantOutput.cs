using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the subscription grant that is deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteSubscriptionGrantOutput>))]
public sealed class StatusDeleteSubscriptionGrantOutput : OpenStringEnum<StatusDeleteSubscriptionGrantOutput>
{
    private StatusDeleteSubscriptionGrantOutput(string value) : base(value)
    {
    }

    public static readonly StatusDeleteSubscriptionGrantOutput Pending = new("PENDING");

    public static readonly StatusDeleteSubscriptionGrantOutput InProgress = new("IN_PROGRESS");

    public static readonly StatusDeleteSubscriptionGrantOutput GrantFailed = new("GRANT_FAILED");

    public static readonly StatusDeleteSubscriptionGrantOutput RevokeFailed = new("REVOKE_FAILED");

    public static readonly StatusDeleteSubscriptionGrantOutput GrantAndRevokeFailed = new("GRANT_AND_REVOKE_FAILED");

    public static readonly StatusDeleteSubscriptionGrantOutput Completed = new("COMPLETED");

    public static readonly StatusDeleteSubscriptionGrantOutput Inaccessible = new("INACCESSIBLE");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onGrantFailed,
        Func<TResult> onRevokeFailed,
        Func<TResult> onGrantAndRevokeFailed,
        Func<TResult> onCompleted,
        Func<TResult> onInaccessible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == GrantFailed => onGrantFailed(),
            _ when this == RevokeFailed => onRevokeFailed(),
            _ when this == GrantAndRevokeFailed => onGrantAndRevokeFailed(),
            _ when this == Completed => onCompleted(),
            _ when this == Inaccessible => onInaccessible(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onGrantFailed,
        Action onRevokeFailed,
        Action onGrantAndRevokeFailed,
        Action onCompleted,
        Action onInaccessible,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == GrantFailed) onGrantFailed();
        else if (this == RevokeFailed) onRevokeFailed();
        else if (this == GrantAndRevokeFailed) onGrantAndRevokeFailed();
        else if (this == Completed) onCompleted();
        else if (this == Inaccessible) onInaccessible();
        else otherwise(Value);
    }
}

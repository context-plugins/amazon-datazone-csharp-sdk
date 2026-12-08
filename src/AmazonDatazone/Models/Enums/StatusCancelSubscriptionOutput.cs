using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the request to cancel the subscription.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCancelSubscriptionOutput>))]
public sealed class StatusCancelSubscriptionOutput : OpenStringEnum<StatusCancelSubscriptionOutput>
{
    private StatusCancelSubscriptionOutput(string value) : base(value)
    {
    }

    public static readonly StatusCancelSubscriptionOutput Approved = new("APPROVED");

    public static readonly StatusCancelSubscriptionOutput Revoked = new("REVOKED");

    public static readonly StatusCancelSubscriptionOutput Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onApproved,
        Func<TResult> onRevoked,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Revoked => onRevoked(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved, Action onRevoked, Action onCancelled, Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Revoked) onRevoked();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}

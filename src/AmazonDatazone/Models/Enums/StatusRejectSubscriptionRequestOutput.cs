using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the subscription request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRejectSubscriptionRequestOutput>))]
public sealed class StatusRejectSubscriptionRequestOutput : OpenStringEnum<StatusRejectSubscriptionRequestOutput>
{
    private StatusRejectSubscriptionRequestOutput(string value) : base(value)
    {
    }

    public static readonly StatusRejectSubscriptionRequestOutput Pending = new("PENDING");

    public static readonly StatusRejectSubscriptionRequestOutput Accepted = new("ACCEPTED");

    public static readonly StatusRejectSubscriptionRequestOutput Rejected = new("REJECTED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAccepted,
        Func<TResult> onRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Accepted => onAccepted(),
            _ when this == Rejected => onRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onAccepted, Action onRejected, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Accepted) onAccepted();
        else if (this == Rejected) onRejected();
        else otherwise(Value);
    }
}

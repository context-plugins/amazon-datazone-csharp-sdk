using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListSubscriptions>))]
public sealed class StatusListSubscriptions : OpenStringEnum<StatusListSubscriptions>
{
    private StatusListSubscriptions(string value) : base(value)
    {
    }

    public static readonly StatusListSubscriptions Approved = new("APPROVED");

    public static readonly StatusListSubscriptions Revoked = new("REVOKED");

    public static readonly StatusListSubscriptions Cancelled = new("CANCELLED");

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

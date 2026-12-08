using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status included in the notification.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusNotificationOutput>))]
public sealed class StatusNotificationOutput : OpenStringEnum<StatusNotificationOutput>
{
    private StatusNotificationOutput(string value) : base(value)
    {
    }

    public static readonly StatusNotificationOutput Active = new("ACTIVE");

    public static readonly StatusNotificationOutput Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}

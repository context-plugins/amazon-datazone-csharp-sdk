using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// Determines the subscription grant creation mode for this target, defining if grants are auto-created upon subscription approval or managed manually.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SubscriptionGrantCreationMode>))]
public sealed class SubscriptionGrantCreationMode : OpenStringEnum<SubscriptionGrantCreationMode>
{
    private SubscriptionGrantCreationMode(string value) : base(value)
    {
    }

    public static readonly SubscriptionGrantCreationMode Automatic = new("AUTOMATIC");

    public static readonly SubscriptionGrantCreationMode Manual = new("MANUAL");

    public TResult Match<TResult>(Func<TResult> onAutomatic, Func<TResult> onManual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic, Action onManual, Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}

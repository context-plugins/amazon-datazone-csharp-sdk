using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the project profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantIaslyb>))]
public sealed class StatusVariantIaslyb : OpenStringEnum<StatusVariantIaslyb>
{
    private StatusVariantIaslyb(string value) : base(value)
    {
    }

    public static readonly StatusVariantIaslyb Enabled = new("ENABLED");

    public static readonly StatusVariantIaslyb Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}

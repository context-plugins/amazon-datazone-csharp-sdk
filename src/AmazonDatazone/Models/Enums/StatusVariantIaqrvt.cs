using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of a project profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantIaqrvt>))]
public sealed class StatusVariantIaqrvt : OpenStringEnum<StatusVariantIaqrvt>
{
    private StatusVariantIaqrvt(string value) : base(value)
    {
    }

    public static readonly StatusVariantIaqrvt Enabled = new("ENABLED");

    public static readonly StatusVariantIaqrvt Disabled = new("DISABLED");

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

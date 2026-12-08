using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status to be updated as part of the UpdateGlossary action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantNvgvgb>))]
public sealed class StatusVariantNvgvgb : OpenStringEnum<StatusVariantNvgvgb>
{
    private StatusVariantNvgvgb(string value) : base(value)
    {
    }

    public static readonly StatusVariantNvgvgb Disabled = new("DISABLED");

    public static readonly StatusVariantNvgvgb Enabled = new("ENABLED");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}

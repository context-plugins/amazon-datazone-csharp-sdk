using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the business glossary term.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGlossaryTermItem>))]
public sealed class StatusGlossaryTermItem : OpenStringEnum<StatusGlossaryTermItem>
{
    private StatusGlossaryTermItem(string value) : base(value)
    {
    }

    public static readonly StatusGlossaryTermItem Enabled = new("ENABLED");

    public static readonly StatusGlossaryTermItem Disabled = new("DISABLED");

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

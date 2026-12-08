using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the business glossary.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetGlossaryOutput>))]
public sealed class StatusGetGlossaryOutput : OpenStringEnum<StatusGetGlossaryOutput>
{
    private StatusGetGlossaryOutput(string value) : base(value)
    {
    }

    public static readonly StatusGetGlossaryOutput Disabled = new("DISABLED");

    public static readonly StatusGetGlossaryOutput Enabled = new("ENABLED");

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

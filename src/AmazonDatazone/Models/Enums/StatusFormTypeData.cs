using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the form type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFormTypeData>))]
public sealed class StatusFormTypeData : OpenStringEnum<StatusFormTypeData>
{
    private StatusFormTypeData(string value) : base(value)
    {
    }

    public static readonly StatusFormTypeData Enabled = new("ENABLED");

    public static readonly StatusFormTypeData Disabled = new("DISABLED");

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

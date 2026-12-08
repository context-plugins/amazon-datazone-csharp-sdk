using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The selection mode for the rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelectionMode>))]
public sealed class SelectionMode : OpenStringEnum<SelectionMode>
{
    private SelectionMode(string value) : base(value)
    {
    }

    public static readonly SelectionMode All = new("ALL");

    public static readonly SelectionMode Specific = new("SPECIFIC");

    public TResult Match<TResult>(Func<TResult> onAll, Func<TResult> onSpecific, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Specific => onSpecific(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onSpecific, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Specific) onSpecific();
        else otherwise(Value);
    }
}

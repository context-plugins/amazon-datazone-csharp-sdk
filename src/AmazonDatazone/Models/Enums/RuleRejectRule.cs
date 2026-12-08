using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// Specifies whether you want to reject the top prediction for all targets or none.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleRejectRule>))]
public sealed class RuleRejectRule : OpenStringEnum<RuleRejectRule>
{
    private RuleRejectRule(string value) : base(value)
    {
    }

    public static readonly RuleRejectRule All = new("ALL");

    public static readonly RuleRejectRule None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAll, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onNone, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}

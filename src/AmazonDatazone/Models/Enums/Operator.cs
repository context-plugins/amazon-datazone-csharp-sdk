using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// Specifies the search filter operator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Operator>))]
public sealed class Operator : OpenStringEnum<Operator>
{
    private Operator(string value) : base(value)
    {
    }

    public static readonly Operator Eq = new("EQ");

    public static readonly Operator Le = new("LE");

    public static readonly Operator Lt = new("LT");

    public static readonly Operator Ge = new("GE");

    public static readonly Operator Gt = new("GT");

    public static readonly Operator TextSearch = new("TEXT_SEARCH");

    public TResult Match<TResult>(Func<TResult> onEq,
        Func<TResult> onLe,
        Func<TResult> onLt,
        Func<TResult> onGe,
        Func<TResult> onGt,
        Func<TResult> onTextSearch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eq => onEq(),
            _ when this == Le => onLe(),
            _ when this == Lt => onLt(),
            _ when this == Ge => onGe(),
            _ when this == Gt => onGt(),
            _ when this == TextSearch => onTextSearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onEq,
        Action onLe,
        Action onLt,
        Action onGe,
        Action onGt,
        Action onTextSearch,
        Action<string> otherwise)
    {
        if (this == Eq) onEq();
        else if (this == Le) onLe();
        else if (this == Lt) onLt();
        else if (this == Ge) onGe();
        else if (this == Gt) onGt();
        else if (this == TextSearch) onTextSearch();
        else otherwise(Value);
    }
}

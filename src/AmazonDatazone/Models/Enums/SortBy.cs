using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortBy>))]
public sealed class SortBy : OpenStringEnum<SortBy>
{
    private SortBy(string value) : base(value)
    {
    }

    public static readonly SortBy Name = new("NAME");

    public TResult Match<TResult>(Func<TResult> onName, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Name => onName(),
            _ => otherwise(Value)
        };

    public void Match(Action onName, Action<string> otherwise)
    {
        if (this == Name) onName();
        else otherwise(Value);
    }
}

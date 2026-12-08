using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Direction>))]
public sealed class Direction : OpenStringEnum<Direction>
{
    private Direction(string value) : base(value)
    {
    }

    public static readonly Direction Upstream = new("UPSTREAM");

    public static readonly Direction Downstream = new("DOWNSTREAM");

    public TResult Match<TResult>(Func<TResult> onUpstream,
        Func<TResult> onDownstream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Upstream => onUpstream(),
            _ when this == Downstream => onDownstream(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpstream, Action onDownstream, Action<string> otherwise)
    {
        if (this == Upstream) onUpstream();
        else if (this == Downstream) onDownstream();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The direction to query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RelationDirection>))]
public sealed class RelationDirection : OpenStringEnum<RelationDirection>
{
    private RelationDirection(string value) : base(value)
    {
    }

    public static readonly RelationDirection In = new("IN");

    public static readonly RelationDirection Out = new("OUT");

    public TResult Match<TResult>(Func<TResult> onIn, Func<TResult> onOut, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == In => onIn(),
            _ when this == Out => onOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onIn, Action onOut, Action<string> otherwise)
    {
        if (this == In) onIn();
        else if (this == Out) onOut();
        else otherwise(Value);
    }
}

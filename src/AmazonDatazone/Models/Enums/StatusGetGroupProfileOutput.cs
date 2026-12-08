using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The identifier of the group profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetGroupProfileOutput>))]
public sealed class StatusGetGroupProfileOutput : OpenStringEnum<StatusGetGroupProfileOutput>
{
    private StatusGetGroupProfileOutput(string value) : base(value)
    {
    }

    public static readonly StatusGetGroupProfileOutput Assigned = new("ASSIGNED");

    public static readonly StatusGetGroupProfileOutput NotAssigned = new("NOT_ASSIGNED");

    public TResult Match<TResult>(Func<TResult> onAssigned,
        Func<TResult> onNotAssigned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Assigned => onAssigned(),
            _ when this == NotAssigned => onNotAssigned(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssigned, Action onNotAssigned, Action<string> otherwise)
    {
        if (this == Assigned) onAssigned();
        else if (this == NotAssigned) onNotAssigned();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the group profile that is updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantKcqnwj>))]
public sealed class StatusVariantKcqnwj : OpenStringEnum<StatusVariantKcqnwj>
{
    private StatusVariantKcqnwj(string value) : base(value)
    {
    }

    public static readonly StatusVariantKcqnwj Assigned = new("ASSIGNED");

    public static readonly StatusVariantKcqnwj NotAssigned = new("NOT_ASSIGNED");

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

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of a group profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGroupProfileSummary>))]
public sealed class StatusGroupProfileSummary : OpenStringEnum<StatusGroupProfileSummary>
{
    private StatusGroupProfileSummary(string value) : base(value)
    {
    }

    public static readonly StatusGroupProfileSummary Assigned = new("ASSIGNED");

    public static readonly StatusGroupProfileSummary NotAssigned = new("NOT_ASSIGNED");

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

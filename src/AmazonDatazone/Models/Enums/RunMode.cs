using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The mode of the job run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RunMode>))]
public sealed class RunMode : OpenStringEnum<RunMode>
{
    private RunMode(string value) : base(value)
    {
    }

    public static readonly RunMode Scheduled = new("SCHEDULED");

    public static readonly RunMode OnDemand = new("ON_DEMAND");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onOnDemand,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == OnDemand => onOnDemand(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled, Action onOnDemand, Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == OnDemand) onOnDemand();
        else otherwise(Value);
    }
}

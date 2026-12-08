using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the data source run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonDataZoneRunsApi>))]
public sealed class TypeAmazonDataZoneRunsApi : OpenStringEnum<TypeAmazonDataZoneRunsApi>
{
    private TypeAmazonDataZoneRunsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonDataZoneRunsApi Prioritized = new("PRIORITIZED");

    public static readonly TypeAmazonDataZoneRunsApi Scheduled = new("SCHEDULED");

    public TResult Match<TResult>(Func<TResult> onPrioritized,
        Func<TResult> onScheduled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Prioritized => onPrioritized(),
            _ when this == Scheduled => onScheduled(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrioritized, Action onScheduled, Action<string> otherwise)
    {
        if (this == Prioritized) onPrioritized();
        else if (this == Scheduled) onScheduled();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The job type of a job run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobTypeAmazonDataZoneRunsApi>))]
public sealed class JobTypeAmazonDataZoneRunsApi : OpenStringEnum<JobTypeAmazonDataZoneRunsApi>
{
    private JobTypeAmazonDataZoneRunsApi(string value) : base(value)
    {
    }

    public static readonly JobTypeAmazonDataZoneRunsApi Lineage = new("LINEAGE");

    public TResult Match<TResult>(Func<TResult> onLineage, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lineage => onLineage(),
            _ => otherwise(Value)
        };

    public void Match(Action onLineage, Action<string> otherwise)
    {
        if (this == Lineage) onLineage();
        else otherwise(Value);
    }
}

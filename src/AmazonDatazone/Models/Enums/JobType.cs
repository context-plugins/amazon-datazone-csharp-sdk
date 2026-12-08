using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the job run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobType>))]
public sealed class JobType : OpenStringEnum<JobType>
{
    private JobType(string value) : base(value)
    {
    }

    public static readonly JobType Lineage = new("LINEAGE");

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

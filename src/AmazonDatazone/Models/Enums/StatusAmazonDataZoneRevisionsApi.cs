using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the data product revision.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonDataZoneRevisionsApi>))]
public sealed class StatusAmazonDataZoneRevisionsApi : OpenStringEnum<StatusAmazonDataZoneRevisionsApi>
{
    private StatusAmazonDataZoneRevisionsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonDataZoneRevisionsApi Created = new("CREATED");

    public static readonly StatusAmazonDataZoneRevisionsApi Creating = new("CREATING");

    public static readonly StatusAmazonDataZoneRevisionsApi CreateFailed = new("CREATE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onCreating, Action onCreateFailed, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the data export configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonDataZoneDataExportConfigurationApi>))]
public sealed class StatusAmazonDataZoneDataExportConfigurationApi : OpenStringEnum<StatusAmazonDataZoneDataExportConfigurationApi>
{
    private StatusAmazonDataZoneDataExportConfigurationApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonDataZoneDataExportConfigurationApi Completed = new("COMPLETED");

    public static readonly StatusAmazonDataZoneDataExportConfigurationApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCompleted, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

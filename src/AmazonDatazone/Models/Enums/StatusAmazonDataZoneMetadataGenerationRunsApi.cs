using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the metadata generation run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonDataZoneMetadataGenerationRunsApi>))]
public sealed class StatusAmazonDataZoneMetadataGenerationRunsApi : OpenStringEnum<StatusAmazonDataZoneMetadataGenerationRunsApi>
{
    private StatusAmazonDataZoneMetadataGenerationRunsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonDataZoneMetadataGenerationRunsApi Submitted = new("SUBMITTED");

    public static readonly StatusAmazonDataZoneMetadataGenerationRunsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonDataZoneMetadataGenerationRunsApi Canceled = new("CANCELED");

    public static readonly StatusAmazonDataZoneMetadataGenerationRunsApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAmazonDataZoneMetadataGenerationRunsApi Failed = new("FAILED");

    public static readonly StatusAmazonDataZoneMetadataGenerationRunsApi PartiallySucceeded = new(
        "PARTIALLY_SUCCEEDED");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onInProgress,
        Func<TResult> onCanceled,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onPartiallySucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Canceled => onCanceled(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == PartiallySucceeded => onPartiallySucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onInProgress,
        Action onCanceled,
        Action onSucceeded,
        Action onFailed,
        Action onPartiallySucceeded,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == InProgress) onInProgress();
        else if (this == Canceled) onCanceled();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == PartiallySucceeded) onPartiallySucceeded();
        else otherwise(Value);
    }
}

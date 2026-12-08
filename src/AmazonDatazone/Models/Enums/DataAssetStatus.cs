using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the asset included in the data source run activity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataAssetStatus>))]
public sealed class DataAssetStatus : OpenStringEnum<DataAssetStatus>
{
    private DataAssetStatus(string value) : base(value)
    {
    }

    public static readonly DataAssetStatus Failed = new("FAILED");

    public static readonly DataAssetStatus PublishingFailed = new("PUBLISHING_FAILED");

    public static readonly DataAssetStatus SucceededCreated = new("SUCCEEDED_CREATED");

    public static readonly DataAssetStatus SucceededUpdated = new("SUCCEEDED_UPDATED");

    public static readonly DataAssetStatus SkippedAlreadyImported = new("SKIPPED_ALREADY_IMPORTED");

    public static readonly DataAssetStatus SkippedArchived = new("SKIPPED_ARCHIVED");

    public static readonly DataAssetStatus SkippedNoAccess = new("SKIPPED_NO_ACCESS");

    public static readonly DataAssetStatus Unchanged = new("UNCHANGED");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onPublishingFailed,
        Func<TResult> onSucceededCreated,
        Func<TResult> onSucceededUpdated,
        Func<TResult> onSkippedAlreadyImported,
        Func<TResult> onSkippedArchived,
        Func<TResult> onSkippedNoAccess,
        Func<TResult> onUnchanged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == PublishingFailed => onPublishingFailed(),
            _ when this == SucceededCreated => onSucceededCreated(),
            _ when this == SucceededUpdated => onSucceededUpdated(),
            _ when this == SkippedAlreadyImported => onSkippedAlreadyImported(),
            _ when this == SkippedArchived => onSkippedArchived(),
            _ when this == SkippedNoAccess => onSkippedNoAccess(),
            _ when this == Unchanged => onUnchanged(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed,
        Action onPublishingFailed,
        Action onSucceededCreated,
        Action onSucceededUpdated,
        Action onSkippedAlreadyImported,
        Action onSkippedArchived,
        Action onSkippedNoAccess,
        Action onUnchanged,
        Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == PublishingFailed) onPublishingFailed();
        else if (this == SucceededCreated) onSucceededCreated();
        else if (this == SucceededUpdated) onSucceededUpdated();
        else if (this == SkippedAlreadyImported) onSkippedAlreadyImported();
        else if (this == SkippedArchived) onSkippedArchived();
        else if (this == SkippedNoAccess) onSkippedNoAccess();
        else if (this == Unchanged) onUnchanged();
        else otherwise(Value);
    }
}

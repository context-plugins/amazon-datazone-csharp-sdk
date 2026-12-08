using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The processing status of the data lineage event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProcessingStatusLineageEventSummary>))]
public sealed class ProcessingStatusLineageEventSummary : OpenStringEnum<ProcessingStatusLineageEventSummary>
{
    private ProcessingStatusLineageEventSummary(string value) : base(value)
    {
    }

    public static readonly ProcessingStatusLineageEventSummary Requested = new("REQUESTED");

    public static readonly ProcessingStatusLineageEventSummary Processing = new("PROCESSING");

    public static readonly ProcessingStatusLineageEventSummary Success = new("SUCCESS");

    public static readonly ProcessingStatusLineageEventSummary Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onRequested,
        Func<TResult> onProcessing,
        Func<TResult> onSuccess,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Requested => onRequested(),
            _ when this == Processing => onProcessing(),
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequested,
        Action onProcessing,
        Action onSuccess,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Requested) onRequested();
        else if (this == Processing) onProcessing();
        else if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListJobRuns>))]
public sealed class StatusListJobRuns : OpenStringEnum<StatusListJobRuns>
{
    private StatusListJobRuns(string value) : base(value)
    {
    }

    public static readonly StatusListJobRuns Scheduled = new("SCHEDULED");

    public static readonly StatusListJobRuns InProgress = new("IN_PROGRESS");

    public static readonly StatusListJobRuns Success = new("SUCCESS");

    public static readonly StatusListJobRuns PartiallySucceeded = new("PARTIALLY_SUCCEEDED");

    public static readonly StatusListJobRuns Failed = new("FAILED");

    public static readonly StatusListJobRuns Aborted = new("ABORTED");

    public static readonly StatusListJobRuns TimedOut = new("TIMED_OUT");

    public static readonly StatusListJobRuns Canceled = new("CANCELED");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onInProgress,
        Func<TResult> onSuccess,
        Func<TResult> onPartiallySucceeded,
        Func<TResult> onFailed,
        Func<TResult> onAborted,
        Func<TResult> onTimedOut,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == InProgress => onInProgress(),
            _ when this == Success => onSuccess(),
            _ when this == PartiallySucceeded => onPartiallySucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Aborted => onAborted(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled,
        Action onInProgress,
        Action onSuccess,
        Action onPartiallySucceeded,
        Action onFailed,
        Action onAborted,
        Action onTimedOut,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == InProgress) onInProgress();
        else if (this == Success) onSuccess();
        else if (this == PartiallySucceeded) onPartiallySucceeded();
        else if (this == Failed) onFailed();
        else if (this == Aborted) onAborted();
        else if (this == TimedOut) onTimedOut();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListNotebookRuns>))]
public sealed class StatusListNotebookRuns : OpenStringEnum<StatusListNotebookRuns>
{
    private StatusListNotebookRuns(string value) : base(value)
    {
    }

    public static readonly StatusListNotebookRuns Queued = new("QUEUED");

    public static readonly StatusListNotebookRuns Starting = new("STARTING");

    public static readonly StatusListNotebookRuns Running = new("RUNNING");

    public static readonly StatusListNotebookRuns Stopping = new("STOPPING");

    public static readonly StatusListNotebookRuns Stopped = new("STOPPED");

    public static readonly StatusListNotebookRuns Succeeded = new("SUCCEEDED");

    public static readonly StatusListNotebookRuns Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onStarting,
        Func<TResult> onRunning,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Starting => onStarting(),
            _ when this == Running => onRunning(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onStarting,
        Action onRunning,
        Action onStopping,
        Action onStopped,
        Action onSucceeded,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Starting) onStarting();
        else if (this == Running) onRunning();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

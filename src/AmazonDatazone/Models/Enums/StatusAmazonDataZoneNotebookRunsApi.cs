using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the notebook run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonDataZoneNotebookRunsApi>))]
public sealed class StatusAmazonDataZoneNotebookRunsApi : OpenStringEnum<StatusAmazonDataZoneNotebookRunsApi>
{
    private StatusAmazonDataZoneNotebookRunsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonDataZoneNotebookRunsApi Queued = new("QUEUED");

    public static readonly StatusAmazonDataZoneNotebookRunsApi Starting = new("STARTING");

    public static readonly StatusAmazonDataZoneNotebookRunsApi Running = new("RUNNING");

    public static readonly StatusAmazonDataZoneNotebookRunsApi Stopping = new("STOPPING");

    public static readonly StatusAmazonDataZoneNotebookRunsApi Stopped = new("STOPPED");

    public static readonly StatusAmazonDataZoneNotebookRunsApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAmazonDataZoneNotebookRunsApi Failed = new("FAILED");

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

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<NotifyOn>))]
public sealed class NotifyOn : OpenStringEnum<NotifyOn>
{
    private NotifyOn(string value) : base(value)
    {
    }

    public static readonly NotifyOn Succeeded = new("SUCCEEDED");

    public static readonly NotifyOn Failed = new("FAILED");

    public static readonly NotifyOn Stopped = new("STOPPED");

    public static readonly NotifyOn Queued = new("QUEUED");

    public static readonly NotifyOn Starting = new("STARTING");

    public static readonly NotifyOn Running = new("RUNNING");

    public static readonly NotifyOn Stopping = new("STOPPING");

    public TResult Match<TResult>(Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onStopped,
        Func<TResult> onQueued,
        Func<TResult> onStarting,
        Func<TResult> onRunning,
        Func<TResult> onStopping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Stopped => onStopped(),
            _ when this == Queued => onQueued(),
            _ when this == Starting => onStarting(),
            _ when this == Running => onRunning(),
            _ when this == Stopping => onStopping(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded,
        Action onFailed,
        Action onStopped,
        Action onQueued,
        Action onStarting,
        Action onRunning,
        Action onStopping,
        Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Stopped) onStopped();
        else if (this == Queued) onQueued();
        else if (this == Starting) onStarting();
        else if (this == Running) onRunning();
        else if (this == Stopping) onStopping();
        else otherwise(Value);
    }
}

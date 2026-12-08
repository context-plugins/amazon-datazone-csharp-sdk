using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The event type of the open lineage run event summary.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventType>))]
public sealed class EventType : OpenStringEnum<EventType>
{
    private EventType(string value) : base(value)
    {
    }

    public static readonly EventType Start = new("START");

    public static readonly EventType Running = new("RUNNING");

    public static readonly EventType Complete = new("COMPLETE");

    public static readonly EventType Abort = new("ABORT");

    public static readonly EventType Fail = new("FAIL");

    public static readonly EventType Other = new("OTHER");

    public TResult Match<TResult>(Func<TResult> onStart,
        Func<TResult> onRunning,
        Func<TResult> onComplete,
        Func<TResult> onAbort,
        Func<TResult> onFail,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Start => onStart(),
            _ when this == Running => onRunning(),
            _ when this == Complete => onComplete(),
            _ when this == Abort => onAbort(),
            _ when this == Fail => onFail(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onStart,
        Action onRunning,
        Action onComplete,
        Action onAbort,
        Action onFail,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == Start) onStart();
        else if (this == Running) onRunning();
        else if (this == Complete) onComplete();
        else if (this == Abort) onAbort();
        else if (this == Fail) onFail();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}

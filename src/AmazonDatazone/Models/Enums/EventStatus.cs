using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The data lineage event status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventStatus>))]
public sealed class EventStatus : OpenStringEnum<EventStatus>
{
    private EventStatus(string value) : base(value)
    {
    }

    public static readonly EventStatus Requested = new("REQUESTED");

    public static readonly EventStatus Processing = new("PROCESSING");

    public static readonly EventStatus Success = new("SUCCESS");

    public static readonly EventStatus Failed = new("FAILED");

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

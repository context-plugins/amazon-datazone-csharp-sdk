using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the last run of the data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LastRunStatusGetDataSourceOutput>))]
public sealed class LastRunStatusGetDataSourceOutput : OpenStringEnum<LastRunStatusGetDataSourceOutput>
{
    private LastRunStatusGetDataSourceOutput(string value) : base(value)
    {
    }

    public static readonly LastRunStatusGetDataSourceOutput Requested = new("REQUESTED");

    public static readonly LastRunStatusGetDataSourceOutput Running = new("RUNNING");

    public static readonly LastRunStatusGetDataSourceOutput Failed = new("FAILED");

    public static readonly LastRunStatusGetDataSourceOutput PartiallySucceeded = new("PARTIALLY_SUCCEEDED");

    public static readonly LastRunStatusGetDataSourceOutput Success = new("SUCCESS");

    public TResult Match<TResult>(Func<TResult> onRequested,
        Func<TResult> onRunning,
        Func<TResult> onFailed,
        Func<TResult> onPartiallySucceeded,
        Func<TResult> onSuccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Requested => onRequested(),
            _ when this == Running => onRunning(),
            _ when this == Failed => onFailed(),
            _ when this == PartiallySucceeded => onPartiallySucceeded(),
            _ when this == Success => onSuccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequested,
        Action onRunning,
        Action onFailed,
        Action onPartiallySucceeded,
        Action onSuccess,
        Action<string> otherwise)
    {
        if (this == Requested) onRequested();
        else if (this == Running) onRunning();
        else if (this == Failed) onFailed();
        else if (this == PartiallySucceeded) onPartiallySucceeded();
        else if (this == Success) onSuccess();
        else otherwise(Value);
    }
}

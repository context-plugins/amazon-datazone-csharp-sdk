using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of this data source run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetDataSourceRunOutput>))]
public sealed class StatusGetDataSourceRunOutput : OpenStringEnum<StatusGetDataSourceRunOutput>
{
    private StatusGetDataSourceRunOutput(string value) : base(value)
    {
    }

    public static readonly StatusGetDataSourceRunOutput Requested = new("REQUESTED");

    public static readonly StatusGetDataSourceRunOutput Running = new("RUNNING");

    public static readonly StatusGetDataSourceRunOutput Failed = new("FAILED");

    public static readonly StatusGetDataSourceRunOutput PartiallySucceeded = new("PARTIALLY_SUCCEEDED");

    public static readonly StatusGetDataSourceRunOutput Success = new("SUCCESS");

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

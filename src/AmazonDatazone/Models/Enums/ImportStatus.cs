using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The import status that's part of the run lineage summary of a data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImportStatus>))]
public sealed class ImportStatus : OpenStringEnum<ImportStatus>
{
    private ImportStatus(string value) : base(value)
    {
    }

    public static readonly ImportStatus InProgress = new("IN_PROGRESS");

    public static readonly ImportStatus Success = new("SUCCESS");

    public static readonly ImportStatus Failed = new("FAILED");

    public static readonly ImportStatus PartiallySucceeded = new("PARTIALLY_SUCCEEDED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccess,
        Func<TResult> onFailed,
        Func<TResult> onPartiallySucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ when this == PartiallySucceeded => onPartiallySucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onSuccess,
        Action onFailed,
        Action onPartiallySucceeded,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else if (this == PartiallySucceeded) onPartiallySucceeded();
        else otherwise(Value);
    }
}

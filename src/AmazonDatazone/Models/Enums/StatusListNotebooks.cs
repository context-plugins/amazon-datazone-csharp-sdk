using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListNotebooks>))]
public sealed class StatusListNotebooks : OpenStringEnum<StatusListNotebooks>
{
    private StatusListNotebooks(string value) : base(value)
    {
    }

    public static readonly StatusListNotebooks Active = new("ACTIVE");

    public static readonly StatusListNotebooks Archived = new("ARCHIVED");

    public static readonly StatusListNotebooks SyncInProgress = new("SYNC_IN_PROGRESS");

    public static readonly StatusListNotebooks SyncFailed = new("SYNC_FAILED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onArchived,
        Func<TResult> onSyncInProgress,
        Func<TResult> onSyncFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Archived => onArchived(),
            _ when this == SyncInProgress => onSyncInProgress(),
            _ when this == SyncFailed => onSyncFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onArchived,
        Action onSyncInProgress,
        Action onSyncFailed,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Archived) onArchived();
        else if (this == SyncInProgress) onSyncInProgress();
        else if (this == SyncFailed) onSyncFailed();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of a connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Creating = new("CREATING");

    public static readonly Status CreateFailed = new("CREATE_FAILED");

    public static readonly Status Deleting = new("DELETING");

    public static readonly Status DeleteFailed = new("DELETE_FAILED");

    public static readonly Status Ready = new("READY");

    public static readonly Status Updating = new("UPDATING");

    public static readonly Status UpdateFailed = new("UPDATE_FAILED");

    public static readonly Status Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<TResult> onReady,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == Ready => onReady(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreateFailed,
        Action onDeleting,
        Action onDeleteFailed,
        Action onReady,
        Action onUpdating,
        Action onUpdateFailed,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == Ready) onReady();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}

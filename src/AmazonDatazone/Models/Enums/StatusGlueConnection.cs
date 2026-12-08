using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the Amazon Web Services Glue connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGlueConnection>))]
public sealed class StatusGlueConnection : OpenStringEnum<StatusGlueConnection>
{
    private StatusGlueConnection(string value) : base(value)
    {
    }

    public static readonly StatusGlueConnection Creating = new("CREATING");

    public static readonly StatusGlueConnection CreateFailed = new("CREATE_FAILED");

    public static readonly StatusGlueConnection Deleting = new("DELETING");

    public static readonly StatusGlueConnection DeleteFailed = new("DELETE_FAILED");

    public static readonly StatusGlueConnection Ready = new("READY");

    public static readonly StatusGlueConnection Updating = new("UPDATING");

    public static readonly StatusGlueConnection UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusGlueConnection Deleted = new("DELETED");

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

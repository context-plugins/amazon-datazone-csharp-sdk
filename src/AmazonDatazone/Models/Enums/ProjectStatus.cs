using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the Amazon DataZone project that was created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProjectStatus>))]
public sealed class ProjectStatus : OpenStringEnum<ProjectStatus>
{
    private ProjectStatus(string value) : base(value)
    {
    }

    public static readonly ProjectStatus Active = new("ACTIVE");

    public static readonly ProjectStatus Deleting = new("DELETING");

    public static readonly ProjectStatus DeleteFailed = new("DELETE_FAILED");

    public static readonly ProjectStatus Updating = new("UPDATING");

    public static readonly ProjectStatus UpdateFailed = new("UPDATE_FAILED");

    public static readonly ProjectStatus Moving = new("MOVING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onMoving,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Moving => onMoving(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onDeleting,
        Action onDeleteFailed,
        Action onUpdating,
        Action onUpdateFailed,
        Action onMoving,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Moving) onMoving();
        else otherwise(Value);
    }
}

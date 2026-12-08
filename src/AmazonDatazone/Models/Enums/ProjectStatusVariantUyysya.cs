using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the project.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProjectStatusVariantUyysya>))]
public sealed class ProjectStatusVariantUyysya : OpenStringEnum<ProjectStatusVariantUyysya>
{
    private ProjectStatusVariantUyysya(string value) : base(value)
    {
    }

    public static readonly ProjectStatusVariantUyysya Active = new("ACTIVE");

    public static readonly ProjectStatusVariantUyysya Deleting = new("DELETING");

    public static readonly ProjectStatusVariantUyysya DeleteFailed = new("DELETE_FAILED");

    public static readonly ProjectStatusVariantUyysya Updating = new("UPDATING");

    public static readonly ProjectStatusVariantUyysya UpdateFailed = new("UPDATE_FAILED");

    public static readonly ProjectStatusVariantUyysya Moving = new("MOVING");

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

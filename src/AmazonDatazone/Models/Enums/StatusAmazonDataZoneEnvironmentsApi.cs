using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of this Amazon DataZone environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonDataZoneEnvironmentsApi>))]
public sealed class StatusAmazonDataZoneEnvironmentsApi : OpenStringEnum<StatusAmazonDataZoneEnvironmentsApi>
{
    private StatusAmazonDataZoneEnvironmentsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonDataZoneEnvironmentsApi Active = new("ACTIVE");

    public static readonly StatusAmazonDataZoneEnvironmentsApi Creating = new("CREATING");

    public static readonly StatusAmazonDataZoneEnvironmentsApi Updating = new("UPDATING");

    public static readonly StatusAmazonDataZoneEnvironmentsApi Deleting = new("DELETING");

    public static readonly StatusAmazonDataZoneEnvironmentsApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAmazonDataZoneEnvironmentsApi UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusAmazonDataZoneEnvironmentsApi DeleteFailed = new("DELETE_FAILED");

    public static readonly StatusAmazonDataZoneEnvironmentsApi ValidationFailed = new("VALIDATION_FAILED");

    public static readonly StatusAmazonDataZoneEnvironmentsApi Suspended = new("SUSPENDED");

    public static readonly StatusAmazonDataZoneEnvironmentsApi Disabled = new("DISABLED");

    public static readonly StatusAmazonDataZoneEnvironmentsApi Expired = new("EXPIRED");

    public static readonly StatusAmazonDataZoneEnvironmentsApi Deleted = new("DELETED");

    public static readonly StatusAmazonDataZoneEnvironmentsApi Inaccessible = new("INACCESSIBLE");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleteFailed,
        Func<TResult> onValidationFailed,
        Func<TResult> onSuspended,
        Func<TResult> onDisabled,
        Func<TResult> onExpired,
        Func<TResult> onDeleted,
        Func<TResult> onInaccessible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == ValidationFailed => onValidationFailed(),
            _ when this == Suspended => onSuspended(),
            _ when this == Disabled => onDisabled(),
            _ when this == Expired => onExpired(),
            _ when this == Deleted => onDeleted(),
            _ when this == Inaccessible => onInaccessible(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action onDeleteFailed,
        Action onValidationFailed,
        Action onSuspended,
        Action onDisabled,
        Action onExpired,
        Action onDeleted,
        Action onInaccessible,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == ValidationFailed) onValidationFailed();
        else if (this == Suspended) onSuspended();
        else if (this == Disabled) onDisabled();
        else if (this == Expired) onExpired();
        else if (this == Deleted) onDeleted();
        else if (this == Inaccessible) onInaccessible();
        else otherwise(Value);
    }
}

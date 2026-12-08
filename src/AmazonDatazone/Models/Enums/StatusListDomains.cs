using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListDomains>))]
public sealed class StatusListDomains : OpenStringEnum<StatusListDomains>
{
    private StatusListDomains(string value) : base(value)
    {
    }

    public static readonly StatusListDomains Creating = new("CREATING");

    public static readonly StatusListDomains Available = new("AVAILABLE");

    public static readonly StatusListDomains CreationFailed = new("CREATION_FAILED");

    public static readonly StatusListDomains Deleting = new("DELETING");

    public static readonly StatusListDomains Deleted = new("DELETED");

    public static readonly StatusListDomains DeletionFailed = new("DELETION_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onAvailable,
        Func<TResult> onCreationFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onDeletionFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Available => onAvailable(),
            _ when this == CreationFailed => onCreationFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == DeletionFailed => onDeletionFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onAvailable,
        Action onCreationFailed,
        Action onDeleting,
        Action onDeleted,
        Action onDeletionFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Available) onAvailable();
        else if (this == CreationFailed) onCreationFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == DeletionFailed) onDeletionFailed();
        else otherwise(Value);
    }
}

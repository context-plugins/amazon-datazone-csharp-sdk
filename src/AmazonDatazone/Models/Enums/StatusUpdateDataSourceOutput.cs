using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status to be updated as part of the UpdateDataSource action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateDataSourceOutput>))]
public sealed class StatusUpdateDataSourceOutput : OpenStringEnum<StatusUpdateDataSourceOutput>
{
    private StatusUpdateDataSourceOutput(string value) : base(value)
    {
    }

    public static readonly StatusUpdateDataSourceOutput Creating = new("CREATING");

    public static readonly StatusUpdateDataSourceOutput FailedCreation = new("FAILED_CREATION");

    public static readonly StatusUpdateDataSourceOutput Ready = new("READY");

    public static readonly StatusUpdateDataSourceOutput Updating = new("UPDATING");

    public static readonly StatusUpdateDataSourceOutput FailedUpdate = new("FAILED_UPDATE");

    public static readonly StatusUpdateDataSourceOutput Running = new("RUNNING");

    public static readonly StatusUpdateDataSourceOutput Deleting = new("DELETING");

    public static readonly StatusUpdateDataSourceOutput FailedDeletion = new("FAILED_DELETION");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onFailedCreation,
        Func<TResult> onReady,
        Func<TResult> onUpdating,
        Func<TResult> onFailedUpdate,
        Func<TResult> onRunning,
        Func<TResult> onDeleting,
        Func<TResult> onFailedDeletion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == FailedCreation => onFailedCreation(),
            _ when this == Ready => onReady(),
            _ when this == Updating => onUpdating(),
            _ when this == FailedUpdate => onFailedUpdate(),
            _ when this == Running => onRunning(),
            _ when this == Deleting => onDeleting(),
            _ when this == FailedDeletion => onFailedDeletion(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onFailedCreation,
        Action onReady,
        Action onUpdating,
        Action onFailedUpdate,
        Action onRunning,
        Action onDeleting,
        Action onFailedDeletion,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == FailedCreation) onFailedCreation();
        else if (this == Ready) onReady();
        else if (this == Updating) onUpdating();
        else if (this == FailedUpdate) onFailedUpdate();
        else if (this == Running) onRunning();
        else if (this == Deleting) onDeleting();
        else if (this == FailedDeletion) onFailedDeletion();
        else otherwise(Value);
    }
}

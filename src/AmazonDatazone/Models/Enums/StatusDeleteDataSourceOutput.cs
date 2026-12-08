using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of this data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteDataSourceOutput>))]
public sealed class StatusDeleteDataSourceOutput : OpenStringEnum<StatusDeleteDataSourceOutput>
{
    private StatusDeleteDataSourceOutput(string value) : base(value)
    {
    }

    public static readonly StatusDeleteDataSourceOutput Creating = new("CREATING");

    public static readonly StatusDeleteDataSourceOutput FailedCreation = new("FAILED_CREATION");

    public static readonly StatusDeleteDataSourceOutput Ready = new("READY");

    public static readonly StatusDeleteDataSourceOutput Updating = new("UPDATING");

    public static readonly StatusDeleteDataSourceOutput FailedUpdate = new("FAILED_UPDATE");

    public static readonly StatusDeleteDataSourceOutput Running = new("RUNNING");

    public static readonly StatusDeleteDataSourceOutput Deleting = new("DELETING");

    public static readonly StatusDeleteDataSourceOutput FailedDeletion = new("FAILED_DELETION");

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

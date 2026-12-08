using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record StartNotebookRunOutput
{
    /// <summary>
    /// The identifier of the notebook run.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the project that owns the notebook run.
    /// </summary>
    [JsonPropertyName("owningProjectId")]
    public required string OwningProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the notebook.
    /// </summary>
    [JsonPropertyName("notebookId")]
    public required string NotebookId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the schedule associated with the notebook run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleId")]
    public string? ScheduleId { get; init; }

    /// <summary>
    /// The status of the notebook run.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonDataZoneNotebookRunsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ordered list of cells in the notebook run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cellOrder")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? CellOrder
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    /// <summary>
    /// The metadata of the notebook run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The sensitive parameters of the notebook run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeConfiguration")]
    public ComputeConfig? ComputeConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfig? NetworkConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutConfiguration")]
    public TimeoutConfig? TimeoutConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentConfiguration")]
    public EnvironmentConfig? EnvironmentConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfiguration")]
    public StorageConfig? StorageConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationConfiguration")]
    public NotificationConfig? NotificationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerSource")]
    public TriggerSource? TriggerSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public NotebookRunError? Error { get; init; }

    /// <summary>
    /// The timestamp of when the notebook run was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The identifier of the user who created the notebook run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp of when the notebook run was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The identifier of the user who last updated the notebook run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// The timestamp of when the notebook run started executing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public string? StartedAt { get; init; }

    /// <summary>
    /// The timestamp of when the notebook run completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedAt")]
    public string? CompletedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartNotebookRunOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && DomainId.ValueEquals(other.DomainId)
            && OwningProjectId.ValueEquals(other.OwningProjectId)
            && NotebookId.ValueEquals(other.NotebookId)
            && ScheduleId.ValueEquals(other.ScheduleId)
            && Status.ValueEquals(other.Status)
            && CellOrder.ValueEquals(other.CellOrder)
            && Metadata.ValueEquals(other.Metadata)
            && Parameters.ValueEquals(other.Parameters)
            && ComputeConfiguration.ValueEquals(other.ComputeConfiguration)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && TimeoutConfiguration.ValueEquals(other.TimeoutConfiguration)
            && EnvironmentConfiguration.ValueEquals(other.EnvironmentConfiguration)
            && StorageConfiguration.ValueEquals(other.StorageConfiguration)
            && NotificationConfiguration.ValueEquals(other.NotificationConfiguration)
            && TriggerSource.ValueEquals(other.TriggerSource)
            && Error.ValueEquals(other.Error)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && StartedAt.ValueEquals(other.StartedAt)
            && CompletedAt.ValueEquals(other.CompletedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(DomainId);
        hash.AddValue(OwningProjectId);
        hash.AddValue(NotebookId);
        hash.AddValue(ScheduleId);
        hash.AddValue(Status);
        hash.AddValue(CellOrder);
        hash.AddValue(Metadata);
        hash.AddValue(Parameters);
        hash.AddValue(ComputeConfiguration);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(TimeoutConfiguration);
        hash.AddValue(EnvironmentConfiguration);
        hash.AddValue(StorageConfiguration);
        hash.AddValue(NotificationConfiguration);
        hash.AddValue(TriggerSource);
        hash.AddValue(Error);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(StartedAt);
        hash.AddValue(CompletedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

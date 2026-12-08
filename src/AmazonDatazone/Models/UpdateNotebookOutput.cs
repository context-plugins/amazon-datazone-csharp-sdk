using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record UpdateNotebookOutput
{
    /// <summary>
    /// The identifier of the notebook.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the notebook.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the project that owns the notebook.
    /// </summary>
    [JsonPropertyName("owningProjectId")]
    public required string OwningProjectId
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
    /// The ordered list of cells in the notebook.
    /// </summary>
    [JsonPropertyName("cellOrder")]
    public required IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> CellOrder
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionaries();
    }

    /// <summary>
    /// The status of the notebook.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonDataZoneNotebooksApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeAmazonDataZoneNotebooksApi? Type { get; init; }

    /// <summary>
    /// The description of the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp of when the notebook was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The identifier of the user who created the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp of when the notebook was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The identifier of the user who last updated the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// The identifier of the user who locked the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lockedBy")]
    public string? LockedBy { get; init; }

    /// <summary>
    /// The timestamp of when the notebook was locked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lockedAt")]
    public string? LockedAt { get; init; }

    /// <summary>
    /// The timestamp of when the notebook lock expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lockExpiresAt")]
    public string? LockExpiresAt { get; init; }

    /// <summary>
    /// The identifier of the compute associated with the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeId")]
    public string? ComputeId { get; init; }

    /// <summary>
    /// The metadata of the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The sensitive parameters of the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentConfiguration")]
    public EnvironmentConfig? EnvironmentConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public NotebookError? Error { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gitMetadata")]
    public GitMetadata? GitMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateNotebookOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && OwningProjectId.ValueEquals(other.OwningProjectId)
            && DomainId.ValueEquals(other.DomainId)
            && CellOrder.ValueEquals(other.CellOrder)
            && Status.ValueEquals(other.Status)
            && Type.ValueEquals(other.Type)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && LockedBy.ValueEquals(other.LockedBy)
            && LockedAt.ValueEquals(other.LockedAt)
            && LockExpiresAt.ValueEquals(other.LockExpiresAt)
            && ComputeId.ValueEquals(other.ComputeId)
            && Metadata.ValueEquals(other.Metadata)
            && Parameters.ValueEquals(other.Parameters)
            && EnvironmentConfiguration.ValueEquals(other.EnvironmentConfiguration)
            && Error.ValueEquals(other.Error)
            && GitMetadata.ValueEquals(other.GitMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(OwningProjectId);
        hash.AddValue(DomainId);
        hash.AddValue(CellOrder);
        hash.AddValue(Status);
        hash.AddValue(Type);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(LockedBy);
        hash.AddValue(LockedAt);
        hash.AddValue(LockExpiresAt);
        hash.AddValue(ComputeId);
        hash.AddValue(Metadata);
        hash.AddValue(Parameters);
        hash.AddValue(EnvironmentConfiguration);
        hash.AddValue(Error);
        hash.AddValue(GitMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

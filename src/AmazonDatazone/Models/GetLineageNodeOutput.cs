using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record GetLineageNodeOutput
{
    /// <summary>
    /// The ID of the domain where you're getting the data lineage node.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the data lineage node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the data lineage node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp at which the data lineage node was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The user who created the data lineage node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp at which the data lineage node was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The user who updated the data lineage node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// The ID of the data lineage node.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the type of the specified data lineage node.
    /// </summary>
    [JsonPropertyName("typeName")]
    public required string TypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision type of the specified data lineage node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("typeRevision")]
    public string? TypeRevision { get; init; }

    /// <summary>
    /// The source identifier of the data lineage node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceIdentifier")]
    public string? SourceIdentifier { get; init; }

    /// <summary>
    /// The timestamp of the event described in the data lineage node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTimestamp")]
    public string? EventTimestamp { get; init; }

    /// <summary>
    /// The metadata of the specified data lineage node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formsOutput")]
    public IReadOnlyList<FormOutput>? FormsOutput { get; init; }

    /// <summary>
    /// The upstream nodes of the specified data lineage node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upstreamNodes")]
    public IReadOnlyList<LineageNodeReference>? UpstreamNodes { get; init; }

    /// <summary>
    /// The downsteam nodes of the specified data lineage node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("downstreamNodes")]
    public IReadOnlyList<LineageNodeReference>? DownstreamNodes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetLineageNodeOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainId.ValueEquals(other.DomainId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && Id.ValueEquals(other.Id)
            && TypeName.ValueEquals(other.TypeName)
            && TypeRevision.ValueEquals(other.TypeRevision)
            && SourceIdentifier.ValueEquals(other.SourceIdentifier)
            && EventTimestamp.ValueEquals(other.EventTimestamp)
            && FormsOutput.ValueEquals(other.FormsOutput)
            && UpstreamNodes.ValueEquals(other.UpstreamNodes)
            && DownstreamNodes.ValueEquals(other.DownstreamNodes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(Id);
        hash.AddValue(TypeName);
        hash.AddValue(TypeRevision);
        hash.AddValue(SourceIdentifier);
        hash.AddValue(EventTimestamp);
        hash.AddValue(FormsOutput);
        hash.AddValue(UpstreamNodes);
        hash.AddValue(DownstreamNodes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

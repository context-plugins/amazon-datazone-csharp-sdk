using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record GetFormTypeOutput
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this metadata form type exists.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the metadata form type.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision of the metadata form type.
    /// </summary>
    [JsonPropertyName("revision")]
    public required string Revision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("model")]
    public required Model Model
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the project that owns this metadata form type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owningProjectId")]
    public string? OwningProjectId { get; init; }

    /// <summary>
    /// The ID of the Amazon DataZone domain in which the metadata form type was originally created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originDomainId")]
    public string? OriginDomainId { get; init; }

    /// <summary>
    /// The ID of the project in which this metadata form type was originally created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originProjectId")]
    public string? OriginProjectId { get; init; }

    /// <summary>
    /// The status of the metadata form type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonDataZoneFormTypesApi? Status { get; init; }

    /// <summary>
    /// The timestamp of when this metadata form type was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Amazon DataZone user who created this metadata form type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The description of the metadata form type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The imports of the metadata form type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imports")]
    public IReadOnlyList<Import>? Imports { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetFormTypeOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainId.ValueEquals(other.DomainId)
            && Name.ValueEquals(other.Name)
            && Revision.ValueEquals(other.Revision)
            && Model.ValueEquals(other.Model)
            && OwningProjectId.ValueEquals(other.OwningProjectId)
            && OriginDomainId.ValueEquals(other.OriginDomainId)
            && OriginProjectId.ValueEquals(other.OriginProjectId)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && Description.ValueEquals(other.Description)
            && Imports.ValueEquals(other.Imports)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainId);
        hash.AddValue(Name);
        hash.AddValue(Revision);
        hash.AddValue(Model);
        hash.AddValue(OwningProjectId);
        hash.AddValue(OriginDomainId);
        hash.AddValue(OriginProjectId);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(Description);
        hash.AddValue(Imports);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record CreateDomainUnitOutput
{
    /// <summary>
    /// The ID of the domain unit.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the domain where the domain unit was created.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the domain unit.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the parent domain unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentDomainUnitId")]
    public string? ParentDomainUnitId { get; init; }

    /// <summary>
    /// The description of the domain unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The owners of the domain unit.
    /// </summary>
    [JsonPropertyName("owners")]
    public required IReadOnlyList<DomainUnitOwnerProperties> Owners
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IDs of the ancestor domain units.
    /// </summary>
    [JsonPropertyName("ancestorDomainUnitIds")]
    public required IReadOnlyList<string> AncestorDomainUnitIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp at which the domain unit was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The user who created the domain unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDomainUnitOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && DomainId.ValueEquals(other.DomainId)
            && Name.ValueEquals(other.Name)
            && ParentDomainUnitId.ValueEquals(other.ParentDomainUnitId)
            && Description.ValueEquals(other.Description)
            && Owners.ValueEquals(other.Owners)
            && AncestorDomainUnitIds.ValueEquals(other.AncestorDomainUnitIds)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(DomainId);
        hash.AddValue(Name);
        hash.AddValue(ParentDomainUnitId);
        hash.AddValue(Description);
        hash.AddValue(Owners);
        hash.AddValue(AncestorDomainUnitIds);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

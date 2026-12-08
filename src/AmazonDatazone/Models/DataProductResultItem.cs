using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record DataProductResultItem
{
    /// <summary>
    /// The ID of the domain where the data product lives.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the data product.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the data product.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the owning project of the data product.
    /// </summary>
    [JsonPropertyName("owningProjectId")]
    public required string OwningProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The glossary terms of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// The timestamp at which the data product was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The user who created the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp at which first revision of the data product was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstRevisionCreatedAt")]
    public DateTimeOffset? FirstRevisionCreatedAt { get; init; }

    /// <summary>
    /// The user who created the first revision of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstRevisionCreatedBy")]
    public string? FirstRevisionCreatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAttributes")]
    public DataProductItemAdditionalAttributes? AdditionalAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataProductResultItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainId.ValueEquals(other.DomainId)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && OwningProjectId.ValueEquals(other.OwningProjectId)
            && Description.ValueEquals(other.Description)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && FirstRevisionCreatedAt.ValueEquals(other.FirstRevisionCreatedAt)
            && FirstRevisionCreatedBy.ValueEquals(other.FirstRevisionCreatedBy)
            && AdditionalAttributes.ValueEquals(other.AdditionalAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainId);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(OwningProjectId);
        hash.AddValue(Description);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(FirstRevisionCreatedAt);
        hash.AddValue(FirstRevisionCreatedBy);
        hash.AddValue(AdditionalAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

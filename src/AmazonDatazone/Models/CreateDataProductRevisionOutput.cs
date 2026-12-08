using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record CreateDataProductRevisionOutput
{
    /// <summary>
    /// The ID of the domain where data product revision is created.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the data product revision.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision of the data product revision.
    /// </summary>
    [JsonPropertyName("revision")]
    public required string Revision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the owning project of the data product revision.
    /// </summary>
    [JsonPropertyName("owningProjectId")]
    public required string OwningProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the data product revision.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the data product revision.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonDataZoneRevisionsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the data product revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The glossary terms of the data product revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// The data assets of the data product revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("items")]
    public IReadOnlyList<DataProductItem>? Items { get; init; }

    /// <summary>
    /// The metadata forms of the data product revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formsOutput")]
    public IReadOnlyList<FormOutput>? FormsOutput { get; init; }

    /// <summary>
    /// The timestamp at which the data product revision is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The user who created the data product revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp at which the first revision of the data product is created.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDataProductRevisionOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainId.ValueEquals(other.DomainId)
            && Id.ValueEquals(other.Id)
            && Revision.ValueEquals(other.Revision)
            && OwningProjectId.ValueEquals(other.OwningProjectId)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && Description.ValueEquals(other.Description)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && Items.ValueEquals(other.Items)
            && FormsOutput.ValueEquals(other.FormsOutput)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && FirstRevisionCreatedAt.ValueEquals(other.FirstRevisionCreatedAt)
            && FirstRevisionCreatedBy.ValueEquals(other.FirstRevisionCreatedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainId);
        hash.AddValue(Id);
        hash.AddValue(Revision);
        hash.AddValue(OwningProjectId);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(Description);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(Items);
        hash.AddValue(FormsOutput);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(FirstRevisionCreatedAt);
        hash.AddValue(FirstRevisionCreatedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

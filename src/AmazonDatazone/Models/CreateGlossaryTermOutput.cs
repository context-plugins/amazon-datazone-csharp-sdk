using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record CreateGlossaryTermOutput
{
    /// <summary>
    /// The ID of this business glossary term.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon DataZone domain in which this business glossary term is created.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the business glossary in which this term is created.
    /// </summary>
    [JsonPropertyName("glossaryId")]
    public required string GlossaryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of this business glossary term.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of this business glossary term.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonDataZoneGlossaryTermsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The short description of this business glossary term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shortDescription")]
    public string? ShortDescription { get; init; }

    /// <summary>
    /// The long description of this business glossary term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("longDescription")]
    public string? LongDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("termRelations")]
    public TermRelations? TermRelations { get; init; }

    /// <summary>
    /// The usage restriction of the restricted glossary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usageRestrictions")]
    public IReadOnlyList<UsageRestriction>? UsageRestrictions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateGlossaryTermOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && DomainId.ValueEquals(other.DomainId)
            && GlossaryId.ValueEquals(other.GlossaryId)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && ShortDescription.ValueEquals(other.ShortDescription)
            && LongDescription.ValueEquals(other.LongDescription)
            && TermRelations.ValueEquals(other.TermRelations)
            && UsageRestrictions.ValueEquals(other.UsageRestrictions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(DomainId);
        hash.AddValue(GlossaryId);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(ShortDescription);
        hash.AddValue(LongDescription);
        hash.AddValue(TermRelations);
        hash.AddValue(UsageRestrictions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

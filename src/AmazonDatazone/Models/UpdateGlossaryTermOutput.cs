using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record UpdateGlossaryTermOutput
{
    /// <summary>
    /// The identifier of the business glossary term that is to be updated.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a business glossary term is to be updated.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the business glossary in which a term is to be updated.
    /// </summary>
    [JsonPropertyName("glossaryId")]
    public required string GlossaryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name to be updated as part of the UpdateGlossaryTerm action.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status to be updated as part of the UpdateGlossaryTerm action.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVariantJnvlzk Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The short description to be updated as part of the UpdateGlossaryTerm action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shortDescription")]
    public string? ShortDescription { get; init; }

    /// <summary>
    /// The long description to be updated as part of the UpdateGlossaryTerm action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("longDescription")]
    public string? LongDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("termRelations")]
    public TermRelations? TermRelations { get; init; }

    /// <summary>
    /// The usage restriction of a term within a restricted glossary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usageRestrictions")]
    public IReadOnlyList<UsageRestriction>? UsageRestrictions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateGlossaryTermOutput? other)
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

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsEntitiesEntityIdentifierDisassociateGovernedTermsRequest
{
    /// <summary>
    /// The restricted glossary terms that you want to disassociate from an asset.
    /// </summary>
    [JsonPropertyName("governedGlossaryTerms")]
    public required IReadOnlyList<string> GovernedGlossaryTerms
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsEntitiesEntityIdentifierDisassociateGovernedTermsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GovernedGlossaryTerms.ValueEquals(other.GovernedGlossaryTerms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GovernedGlossaryTerms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

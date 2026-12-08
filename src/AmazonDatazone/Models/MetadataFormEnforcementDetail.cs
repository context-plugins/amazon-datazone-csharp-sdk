using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record MetadataFormEnforcementDetail
{
    /// <summary>
    /// The required metadata forms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredMetadataForms")]
    public IReadOnlyList<MetadataFormReference>? RequiredMetadataForms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetadataFormEnforcementDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RequiredMetadataForms.ValueEquals(other.RequiredMetadataForms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RequiredMetadataForms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

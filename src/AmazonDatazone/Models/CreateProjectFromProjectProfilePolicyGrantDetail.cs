using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record CreateProjectFromProjectProfilePolicyGrantDetail
{
    /// <summary>
    /// Specifies whether to include child domain units when creating a project from project profile policy grant details
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeChildDomainUnits")]
    public bool? IncludeChildDomainUnits { get; init; }

    /// <summary>
    /// Specifies project profiles when creating a project from project profile policy grant details
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectProfiles")]
    public IReadOnlyList<string>? ProjectProfiles { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateProjectFromProjectProfilePolicyGrantDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IncludeChildDomainUnits.ValueEquals(other.IncludeChildDomainUnits)
            && ProjectProfiles.ValueEquals(other.ProjectProfiles)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IncludeChildDomainUnits);
        hash.AddValue(ProjectProfiles);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

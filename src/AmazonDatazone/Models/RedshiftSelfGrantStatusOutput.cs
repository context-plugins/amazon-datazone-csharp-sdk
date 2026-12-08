using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record RedshiftSelfGrantStatusOutput
{
    /// <summary>
    /// The details for the self granting status for an Amazon Redshift data source.
    /// </summary>
    [JsonPropertyName("selfGrantStatusDetails")]
    public required IReadOnlyList<SelfGrantStatusDetail> SelfGrantStatusDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RedshiftSelfGrantStatusOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SelfGrantStatusDetails.ValueEquals(other.SelfGrantStatusDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SelfGrantStatusDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

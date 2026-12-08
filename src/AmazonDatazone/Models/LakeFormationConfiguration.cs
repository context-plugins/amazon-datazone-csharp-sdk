using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record LakeFormationConfiguration
{
    /// <summary>
    /// The role that is used to manage read/write access to the chosen Amazon S3 bucket(s) for Data Lake using Amazon Web Services Lake Formation hybrid access mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locationRegistrationRole")]
    public string? LocationRegistrationRole { get; init; }

    /// <summary>
    /// Specifies certain Amazon S3 locations if you do not want Amazon DataZone to automatically register them in hybrid mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locationRegistrationExcludeS3Locations")]
    public IReadOnlyList<string>? LocationRegistrationExcludeS3Locations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LakeFormationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationRegistrationRole.ValueEquals(other.LocationRegistrationRole)
            && LocationRegistrationExcludeS3Locations.ValueEquals(other.LocationRegistrationExcludeS3Locations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocationRegistrationRole);
        hash.AddValue(LocationRegistrationExcludeS3Locations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

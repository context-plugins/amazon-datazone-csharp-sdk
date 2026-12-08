using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsEnvironmentProfilesRequestUpdateEnvironmentProfile
{
    /// <summary>
    /// The name to be updated as part of the UpdateEnvironmentProfile action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description to be updated as part of the UpdateEnvironmentProfile action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The user parameters to be updated as part of the UpdateEnvironmentProfile action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userParameters")]
    public IReadOnlyList<EnvironmentParameter>? UserParameters { get; init; }

    /// <summary>
    /// The Amazon Web Services account in which a specified environment profile is to be udpated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountId")]
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region in which a specified environment profile is to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountRegion")]
    public string? AwsAccountRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsEnvironmentProfilesRequestUpdateEnvironmentProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && UserParameters.ValueEquals(other.UserParameters)
            && AwsAccountId.ValueEquals(other.AwsAccountId)
            && AwsAccountRegion.ValueEquals(other.AwsAccountRegion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(UserParameters);
        hash.AddValue(AwsAccountId);
        hash.AddValue(AwsAccountRegion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

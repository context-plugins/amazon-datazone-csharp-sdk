using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record PhysicalConnectionRequirements
{
    /// <summary>
    /// The subnet ID of the physical connection requirements of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The subnet ID list of the physical connection requirements of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetIdList")]
    public IReadOnlyList<string>? SubnetIdList { get; init; }

    /// <summary>
    /// The group ID list of the physical connection requirements of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroupIdList")]
    public IReadOnlyList<string>? SecurityGroupIdList { get; init; }

    /// <summary>
    /// The availability zone of the physical connection requirements of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availabilityZone")]
    public string? AvailabilityZone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PhysicalConnectionRequirements? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetId.ValueEquals(other.SubnetId)
            && SubnetIdList.ValueEquals(other.SubnetIdList)
            && SecurityGroupIdList.ValueEquals(other.SecurityGroupIdList)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetId);
        hash.AddValue(SubnetIdList);
        hash.AddValue(SecurityGroupIdList);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

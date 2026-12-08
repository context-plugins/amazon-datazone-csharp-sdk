using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record VpcPropertiesOutput
{
    /// <summary>
    /// The identifier of the VPC.
    /// </summary>
    [JsonPropertyName("vpcId")]
    public required string VpcId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subnet IDs of the VPC connection.
    /// </summary>
    [JsonPropertyName("subnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the VPC connection.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVpcPropertiesOutput Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The security group ID of the VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroupId")]
    public string? SecurityGroupId { get; init; }

    /// <summary>
    /// The Amazon Web Services Glue connection names associated with the VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueConnectionNames")]
    public IReadOnlyList<string>? GlueConnectionNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcPropertiesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcId.ValueEquals(other.VpcId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && Status.ValueEquals(other.Status)
            && SecurityGroupId.ValueEquals(other.SecurityGroupId)
            && GlueConnectionNames.ValueEquals(other.GlueConnectionNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetIds);
        hash.AddValue(Status);
        hash.AddValue(SecurityGroupId);
        hash.AddValue(GlueConnectionNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record PhysicalEndpoint
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsLocation")]
    public AwsLocation? AwsLocation { get; init; }

    /// <summary>
    /// The Amazon Web Services Glue connection name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueConnectionName")]
    public string? GlueConnectionName { get; init; }

    /// <summary>
    /// The Amazon Web Services Glue connection names in the physical endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueConnectionNames")]
    public IReadOnlyList<string>? GlueConnectionNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueConnection")]
    public GlueConnection? GlueConnection { get; init; }

    /// <summary>
    /// Specified whether trusted identity propagation for the connection is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableTrustedIdentityPropagation")]
    public bool? EnableTrustedIdentityPropagation { get; init; }

    /// <summary>
    /// The host in the physical endpoints of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("host")]
    public string? Host { get; init; }

    /// <summary>
    /// The port in the physical endpoints of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("port")]
    public int? Port { get; init; }

    /// <summary>
    /// The protocol in the physical endpoints of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocol")]
    public Protocol? Protocol { get; init; }

    /// <summary>
    /// The stage in the physical endpoints of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public string? Stage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PhysicalEndpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AwsLocation.ValueEquals(other.AwsLocation)
            && GlueConnectionName.ValueEquals(other.GlueConnectionName)
            && GlueConnectionNames.ValueEquals(other.GlueConnectionNames)
            && GlueConnection.ValueEquals(other.GlueConnection)
            && EnableTrustedIdentityPropagation.ValueEquals(other.EnableTrustedIdentityPropagation)
            && Host.ValueEquals(other.Host)
            && Port.ValueEquals(other.Port)
            && Protocol.ValueEquals(other.Protocol)
            && Stage.ValueEquals(other.Stage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AwsLocation);
        hash.AddValue(GlueConnectionName);
        hash.AddValue(GlueConnectionNames);
        hash.AddValue(GlueConnection);
        hash.AddValue(EnableTrustedIdentityPropagation);
        hash.AddValue(Host);
        hash.AddValue(Port);
        hash.AddValue(Protocol);
        hash.AddValue(Stage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

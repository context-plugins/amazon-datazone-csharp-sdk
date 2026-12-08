using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsConnectionsRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsLocation")]
    public AwsLocation? AwsLocation { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The configurations of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

    /// <summary>
    /// A connection description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the environment where the connection is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentIdentifier")]
    public string? EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The connection name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("props")]
    public ConnectionPropertiesInput? Props { get; init; }

    /// <summary>
    /// Specifies whether the trusted identity propagation is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableTrustedIdentityPropagation")]
    public bool? EnableTrustedIdentityPropagation { get; init; }

    /// <summary>
    /// The scope of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public Scope? Scope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsConnectionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AwsLocation.ValueEquals(other.AwsLocation)
            && ClientToken.ValueEquals(other.ClientToken)
            && Configurations.ValueEquals(other.Configurations)
            && Description.ValueEquals(other.Description)
            && EnvironmentIdentifier.ValueEquals(other.EnvironmentIdentifier)
            && Name.ValueEquals(other.Name)
            && Props.ValueEquals(other.Props)
            && EnableTrustedIdentityPropagation.ValueEquals(other.EnableTrustedIdentityPropagation)
            && Scope.ValueEquals(other.Scope)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AwsLocation);
        hash.AddValue(ClientToken);
        hash.AddValue(Configurations);
        hash.AddValue(Description);
        hash.AddValue(EnvironmentIdentifier);
        hash.AddValue(Name);
        hash.AddValue(Props);
        hash.AddValue(EnableTrustedIdentityPropagation);
        hash.AddValue(Scope);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

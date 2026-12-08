using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsSubscriptionGrantsRequest
{
    /// <summary>
    /// The ID of the environment in which the subscription grant is created.
    /// </summary>
    [JsonPropertyName("environmentIdentifier")]
    public required string EnvironmentIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the subscription target for which the subscription grant is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriptionTargetIdentifier")]
    public string? SubscriptionTargetIdentifier { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("grantedEntity")]
    public required GrantedEntityInput GrantedEntity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The names of the assets for which the subscription grant is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetTargetNames")]
    public IReadOnlyList<AssetTargetNameMap>? AssetTargetNames { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsSubscriptionGrantsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnvironmentIdentifier.ValueEquals(other.EnvironmentIdentifier)
            && SubscriptionTargetIdentifier.ValueEquals(other.SubscriptionTargetIdentifier)
            && GrantedEntity.ValueEquals(other.GrantedEntity)
            && AssetTargetNames.ValueEquals(other.AssetTargetNames)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnvironmentIdentifier);
        hash.AddValue(SubscriptionTargetIdentifier);
        hash.AddValue(GrantedEntity);
        hash.AddValue(AssetTargetNames);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

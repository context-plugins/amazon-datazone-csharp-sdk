using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsSubscriptionRequestsAcceptRequest
{
    /// <summary>
    /// A description that specifies the reason for accepting the specified subscription request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decisionComment")]
    public string? DecisionComment { get; init; }

    /// <summary>
    /// The asset scopes of the accept subscription request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetScopes")]
    public IReadOnlyList<AcceptedAssetScope>? AssetScopes { get; init; }

    /// <summary>
    /// The asset permissions of the accept subscription request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetPermissions")]
    public IReadOnlyList<AssetPermission>? AssetPermissions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsSubscriptionRequestsAcceptRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DecisionComment.ValueEquals(other.DecisionComment)
            && AssetScopes.ValueEquals(other.AssetScopes)
            && AssetPermissions.ValueEquals(other.AssetPermissions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DecisionComment);
        hash.AddValue(AssetScopes);
        hash.AddValue(AssetPermissions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

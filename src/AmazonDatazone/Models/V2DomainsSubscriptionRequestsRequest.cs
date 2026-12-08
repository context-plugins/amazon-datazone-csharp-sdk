using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsSubscriptionRequestsRequest
{
    /// <summary>
    /// The Amazon DataZone principals for whom the subscription request is created.
    /// </summary>
    [JsonPropertyName("subscribedPrincipals")]
    public required IReadOnlyList<SubscribedPrincipalInput> SubscribedPrincipals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The published asset for which the subscription grant is to be created.
    /// </summary>
    [JsonPropertyName("subscribedListings")]
    public required IReadOnlyList<SubscribedListingInput> SubscribedListings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for the subscription request.
    /// </summary>
    [JsonPropertyName("requestReason")]
    public required string RequestReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The metadata form included in the subscription request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataForms")]
    public IReadOnlyList<FormInput>? MetadataForms { get; init; }

    /// <summary>
    /// The asset permissions of the subscription request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetPermissions")]
    public IReadOnlyList<AssetPermission>? AssetPermissions { get; init; }

    /// <summary>
    /// The asset scopes of the subscription request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetScopes")]
    public IReadOnlyList<AcceptedAssetScope>? AssetScopes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsSubscriptionRequestsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubscribedPrincipals.ValueEquals(other.SubscribedPrincipals)
            && SubscribedListings.ValueEquals(other.SubscribedListings)
            && RequestReason.ValueEquals(other.RequestReason)
            && ClientToken.ValueEquals(other.ClientToken)
            && MetadataForms.ValueEquals(other.MetadataForms)
            && AssetPermissions.ValueEquals(other.AssetPermissions)
            && AssetScopes.ValueEquals(other.AssetScopes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubscribedPrincipals);
        hash.AddValue(SubscribedListings);
        hash.AddValue(RequestReason);
        hash.AddValue(ClientToken);
        hash.AddValue(MetadataForms);
        hash.AddValue(AssetPermissions);
        hash.AddValue(AssetScopes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

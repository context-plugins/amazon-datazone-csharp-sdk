using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the RevokeSubscription operation.
/// </summary>
public sealed record RevokeSubscriptionRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain where you want to revoke a subscription.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the revoked subscription.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsSubscriptionsRevokeRequest? Body { get; init; }
}

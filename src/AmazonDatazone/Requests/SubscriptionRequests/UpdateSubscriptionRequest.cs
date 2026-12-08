using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.SubscriptionRequests;

/// <summary>
/// The inputs of the UpdateSubscriptionRequest operation.
/// </summary>
public sealed record UpdateSubscriptionRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a subscription request is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the subscription request that is to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsSubscriptionRequestsRequestUpdateSubscriptionRequest? Body { get; init; }
}

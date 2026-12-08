using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Subscriptions;

/// <summary>
/// The inputs of the CreateSubscriptionRequest2 operation.
/// </summary>
public sealed record CreateSubscriptionRequest2Request
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the subscription request is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsSubscriptionRequestsRequest? Body { get; init; }
}

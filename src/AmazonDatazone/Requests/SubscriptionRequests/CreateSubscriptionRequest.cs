using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.SubscriptionRequests;

/// <summary>
/// The inputs of the CreateSubscriptionRequest operation.
/// </summary>
public sealed record CreateSubscriptionRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the subscription request is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsSubscriptionRequestsRequest? Body { get; init; }
}

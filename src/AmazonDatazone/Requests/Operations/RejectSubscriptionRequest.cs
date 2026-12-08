using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the RejectSubscriptionRequest operation.
/// </summary>
public sealed record RejectSubscriptionRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which the subscription request was rejected.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the subscription request that was rejected.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsSubscriptionRequestsRejectRequest? Body { get; init; }
}

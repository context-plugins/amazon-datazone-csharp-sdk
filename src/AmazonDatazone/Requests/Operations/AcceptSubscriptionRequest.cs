using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the AcceptSubscriptionRequest operation.
/// </summary>
public sealed record AcceptSubscriptionRequest
{
    /// <summary>
    /// The Amazon DataZone domain where the specified subscription request is being accepted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the subscription request that is to be accepted.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsSubscriptionRequestsAcceptRequest? Body { get; init; }
}

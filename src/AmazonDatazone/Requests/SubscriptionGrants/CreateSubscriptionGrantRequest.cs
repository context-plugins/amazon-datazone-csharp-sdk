using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.SubscriptionGrants;

/// <summary>
/// The inputs of the CreateSubscriptionGrant operation.
/// </summary>
public sealed record CreateSubscriptionGrantRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the subscription grant is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsSubscriptionGrantsRequest? Body { get; init; }
}

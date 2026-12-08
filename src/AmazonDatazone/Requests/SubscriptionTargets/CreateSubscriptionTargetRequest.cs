using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.SubscriptionTargets;

/// <summary>
/// The inputs of the CreateSubscriptionTarget operation.
/// </summary>
public sealed record CreateSubscriptionTargetRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which subscription target is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment in which subscription target is created.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    public V2DomainsEnvironmentsSubscriptionTargetsRequest? Body { get; init; }
}

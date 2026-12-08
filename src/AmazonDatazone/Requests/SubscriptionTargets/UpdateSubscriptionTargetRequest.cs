using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.SubscriptionTargets;

/// <summary>
/// The inputs of the UpdateSubscriptionTarget operation.
/// </summary>
public sealed record UpdateSubscriptionTargetRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a subscription target is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the environment in which a subscription target is to be updated.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    /// <summary>
    /// Identifier of the subscription target that is to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsEnvironmentsSubscriptionTargetsIdentifierRequest? Body { get; init; }
}

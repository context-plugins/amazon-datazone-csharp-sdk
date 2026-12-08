using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the UpdateSubscriptionGrantStatus operation.
/// </summary>
public sealed record UpdateSubscriptionGrantStatusRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a subscription grant status is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the subscription grant the status of which is to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The identifier of the asset the subscription grant status of which is to be updated.
    /// </summary>
    public required string AssetIdentifier { get; init; }

    public V2DomainsSubscriptionGrantsStatusAssetIdentifierRequest? Body { get; init; }
}

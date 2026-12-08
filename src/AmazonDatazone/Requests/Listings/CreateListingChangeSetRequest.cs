using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Listings;

/// <summary>
/// The inputs of the CreateListingChangeSet operation.
/// </summary>
public sealed record CreateListingChangeSetRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsListingsChangeSetRequest? Body { get; init; }
}

using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Listings;

/// <summary>
/// The inputs of the SearchListings operation.
/// </summary>
public sealed record SearchListingsRequest
{
    /// <summary>
    /// The identifier of the domain in which to search listings.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsListingsSearchRequest? Body { get; init; }
}

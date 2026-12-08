namespace AmazonDatazone.Requests.Listings;

/// <summary>
/// The inputs of the GetListing operation.
/// </summary>
public sealed record GetListingRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the listing.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The revision of the listing.
    /// </summary>
    public string? ListingRevision { get; init; }
}

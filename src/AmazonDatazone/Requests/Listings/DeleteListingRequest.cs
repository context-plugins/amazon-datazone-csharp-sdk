namespace AmazonDatazone.Requests.Listings;

/// <summary>
/// The inputs of the DeleteListing operation.
/// </summary>
public sealed record DeleteListingRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the listing to be deleted.
    /// </summary>
    public required string Identifier { get; init; }
}

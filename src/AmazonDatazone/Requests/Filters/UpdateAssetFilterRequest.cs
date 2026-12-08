using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Filters;

/// <summary>
/// The inputs of the UpdateAssetFilter operation.
/// </summary>
public sealed record UpdateAssetFilterRequest
{
    /// <summary>
    /// The ID of the domain where you want to update an asset filter.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the data asset.
    /// </summary>
    public required string AssetIdentifier { get; init; }

    /// <summary>
    /// The ID of the asset filter.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsAssetsFiltersIdentifierRequest? Body { get; init; }
}

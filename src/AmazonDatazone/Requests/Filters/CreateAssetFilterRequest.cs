using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Filters;

/// <summary>
/// The inputs of the CreateAssetFilter operation.
/// </summary>
public sealed record CreateAssetFilterRequest
{
    /// <summary>
    /// The ID of the domain in which you want to create an asset filter.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the data asset.
    /// </summary>
    public required string AssetIdentifier { get; init; }

    public V2DomainsAssetsFiltersRequest? Body { get; init; }
}

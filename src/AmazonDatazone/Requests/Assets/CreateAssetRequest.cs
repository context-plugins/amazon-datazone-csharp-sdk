using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Assets;

/// <summary>
/// The inputs of the CreateAsset operation.
/// </summary>
public sealed record CreateAssetRequest
{
    /// <summary>
    /// Amazon DataZone domain where the asset is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsAssetsRequest? Body { get; init; }
}

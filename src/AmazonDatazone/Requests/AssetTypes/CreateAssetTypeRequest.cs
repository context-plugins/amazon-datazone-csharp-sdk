using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.AssetTypes;

/// <summary>
/// The inputs of the CreateAssetType operation.
/// </summary>
public sealed record CreateAssetTypeRequest
{
    /// <summary>
    /// The unique identifier of the Amazon DataZone domain where the custom asset type is being created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsAssetTypesRequest? Body { get; init; }
}

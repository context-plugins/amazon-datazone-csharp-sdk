using AmazonDatazone.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the BatchPutAttributesMetadata operation.
/// </summary>
public sealed record BatchPutAttributesMetadataRequest
{
    /// <summary>
    /// The domain ID where you want to write the attribute metadata.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The entity type for which you want to write the attribute metadata.
    /// </summary>
    public required EntityTypeAssetListing EntityType { get; init; }

    /// <summary>
    /// The entity ID for which you want to write the attribute metadata.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    public V2DomainsEntitiesEntityIdentifierAttributesMetadataRequest? Body { get; init; }
}

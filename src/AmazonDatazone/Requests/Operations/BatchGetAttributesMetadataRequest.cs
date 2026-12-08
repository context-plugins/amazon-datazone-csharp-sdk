using System.Collections.Generic;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetAttributesMetadata operation.
/// </summary>
public sealed record BatchGetAttributesMetadataRequest
{
    /// <summary>
    /// The domain ID where you want to get the attribute metadata.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The entity type for which you want to get attribute metadata.
    /// </summary>
    public required EntityTypeAssetListing EntityType { get; init; }

    /// <summary>
    /// The entity ID for which you want to get attribute metadata.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    /// <summary>
    /// The attribute identifier.
    /// </summary>
    public required IReadOnlyList<string> AttributeIdentifier { get; init; }

    /// <summary>
    /// The entity revision for which you want to get attribute metadata.
    /// </summary>
    public string? EntityRevision { get; init; }
}

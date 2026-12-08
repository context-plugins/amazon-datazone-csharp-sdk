using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Revisions;

/// <summary>
/// The inputs of the CreateAssetRevision operation.
/// </summary>
public sealed record CreateAssetRevisionRequest
{
    /// <summary>
    /// The unique identifier of the domain where the asset is being revised.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the asset.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsAssetsRevisionsRequest? Body { get; init; }
}

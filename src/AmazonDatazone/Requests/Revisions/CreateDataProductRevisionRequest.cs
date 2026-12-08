using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Revisions;

/// <summary>
/// The inputs of the CreateDataProductRevision operation.
/// </summary>
public sealed record CreateDataProductRevisionRequest
{
    /// <summary>
    /// The ID of the domain where the data product revision is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the data product revision.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsDataProductsRevisionsRequest? Body { get; init; }
}

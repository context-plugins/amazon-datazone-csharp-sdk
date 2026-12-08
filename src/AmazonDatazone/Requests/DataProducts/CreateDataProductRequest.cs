using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.DataProducts;

/// <summary>
/// The inputs of the CreateDataProduct operation.
/// </summary>
public sealed record CreateDataProductRequest
{
    /// <summary>
    /// The ID of the domain where the data product is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsDataProductsRequest? Body { get; init; }
}

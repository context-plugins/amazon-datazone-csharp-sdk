namespace AmazonDatazone.Requests.DataProducts;

/// <summary>
/// The inputs of the GetDataProduct operation.
/// </summary>
public sealed record GetDataProductRequest
{
    /// <summary>
    /// The ID of the domain where the data product lives.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the data product.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The revision of the data product.
    /// </summary>
    public string? Revision { get; init; }
}

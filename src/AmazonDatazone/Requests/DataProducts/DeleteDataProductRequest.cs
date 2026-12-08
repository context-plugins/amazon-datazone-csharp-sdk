namespace AmazonDatazone.Requests.DataProducts;

/// <summary>
/// The inputs of the DeleteDataProduct operation.
/// </summary>
public sealed record DeleteDataProductRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the data product is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the data product that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}

namespace AmazonDatazone.Requests.Filters;

/// <summary>
/// The inputs of the DeleteAssetFilter operation.
/// </summary>
public sealed record DeleteAssetFilterRequest
{
    /// <summary>
    /// The ID of the domain where you want to delete an asset filter.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the data asset.
    /// </summary>
    public required string AssetIdentifier { get; init; }

    /// <summary>
    /// The ID of the asset filter that you want to delete.
    /// </summary>
    public required string Identifier { get; init; }
}

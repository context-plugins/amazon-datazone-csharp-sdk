namespace AmazonDatazone.Requests.Filters;

/// <summary>
/// The inputs of the GetAssetFilter operation.
/// </summary>
public sealed record GetAssetFilterRequest
{
    /// <summary>
    /// The ID of the domain where you want to get an asset filter.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the data asset.
    /// </summary>
    public required string AssetIdentifier { get; init; }

    /// <summary>
    /// The ID of the asset filter.
    /// </summary>
    public required string Identifier { get; init; }
}

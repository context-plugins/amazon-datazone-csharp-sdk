namespace AmazonDatazone.Requests.Assets;

/// <summary>
/// The inputs of the DeleteAsset operation.
/// </summary>
public sealed record DeleteAssetRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the asset is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the asset that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}

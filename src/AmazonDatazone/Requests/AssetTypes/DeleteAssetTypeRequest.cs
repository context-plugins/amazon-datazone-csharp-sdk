namespace AmazonDatazone.Requests.AssetTypes;

/// <summary>
/// The inputs of the DeleteAssetType operation.
/// </summary>
public sealed record DeleteAssetTypeRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the asset type is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the asset type that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}

namespace AmazonDatazone.Requests.AssetTypes;

/// <summary>
/// The inputs of the GetAssetType operation.
/// </summary>
public sealed record GetAssetTypeRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the asset type exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the asset type.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The revision of the asset type.
    /// </summary>
    public string? Revision { get; init; }
}

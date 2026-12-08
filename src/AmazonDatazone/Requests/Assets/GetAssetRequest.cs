namespace AmazonDatazone.Requests.Assets;

/// <summary>
/// The inputs of the GetAsset operation.
/// </summary>
public sealed record GetAssetRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain to which the asset belongs.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the Amazon DataZone asset. This parameter supports either the value of assetId or externalIdentifier as input. If you are passing the value of externalIdentifier, you must prefix this value with externalIdentifer%2F.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The revision of the Amazon DataZone asset.
    /// </summary>
    public string? Revision { get; init; }
}

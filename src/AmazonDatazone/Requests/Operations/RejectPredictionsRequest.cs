using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the RejectPredictions operation.
/// </summary>
public sealed record RejectPredictionsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the prediction.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The revision that is to be made to the asset.
    /// </summary>
    public string? Revision { get; init; }

    public V2DomainsAssetsRejectPredictionsRequest? Body { get; init; }
}

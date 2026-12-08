namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the CancelMetadataGenerationRun operation.
/// </summary>
public sealed record CancelMetadataGenerationRunRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the metadata generation run is to be cancelled.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the metadata generation run.
    /// </summary>
    public required string Identifier { get; init; }
}

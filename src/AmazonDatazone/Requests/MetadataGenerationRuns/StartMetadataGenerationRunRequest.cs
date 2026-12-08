using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.MetadataGenerationRuns;

/// <summary>
/// The inputs of the StartMetadataGenerationRun operation.
/// </summary>
public sealed record StartMetadataGenerationRunRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain where you want to start a metadata generation run.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsMetadataGenerationRunsRequest? Body { get; init; }
}

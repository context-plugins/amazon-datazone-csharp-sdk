using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.MetadataGenerationRuns;

/// <summary>
/// The inputs of the GetMetadataGenerationRun operation.
/// </summary>
public sealed record GetMetadataGenerationRunRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain the metadata generation run of which you want to get.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the metadata generation run.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The type of the metadata generation run.
    /// </summary>
    public TypeVariantVipskw? Type { get; init; }
}

using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.MetadataGenerationRuns;

/// <summary>
/// The inputs of the ListMetadataGenerationRuns operation.
/// </summary>
public sealed record ListMetadataGenerationRunsRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain where you want to list metadata generation runs.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The status of the metadata generation runs.
    /// </summary>
    public StatusListMetadataGenerationRuns? Status { get; init; }

    /// <summary>
    /// The type of the metadata generation runs.
    /// </summary>
    public TypeVariantVipskw? Type { get; init; }

    /// <summary>
    /// When the number of metadata generation runs is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of metadata generation runs, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListMetadataGenerationRuns to list the next set of revisions.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of metadata generation runs to return in a single call to ListMetadataGenerationRuns. When the number of metadata generation runs to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListMetadataGenerationRuns to list the next set of revisions.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The target ID for which you want to list metadata generation runs.
    /// </summary>
    public string? TargetIdentifier { get; init; }
}

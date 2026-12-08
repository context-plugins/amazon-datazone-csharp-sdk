using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Lineage;

/// <summary>
/// The inputs of the ListLineageEvents operation.
/// </summary>
public sealed record ListLineageEventsRequest
{
    /// <summary>
    /// The ID of the domain where you want to list lineage events.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The maximum number of lineage events to return in a single call to ListLineageEvents. When the number of lineage events to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListLineageEvents to list the next set of lineage events.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The after timestamp of a lineage event.
    /// </summary>
    public string? TimestampAfter { get; init; }

    /// <summary>
    /// The before timestamp of a lineage event.
    /// </summary>
    public string? TimestampBefore { get; init; }

    /// <summary>
    /// The processing status of a lineage event.
    /// </summary>
    public ProcessingStatusListLineageEvents? ProcessingStatus { get; init; }

    /// <summary>
    /// The sort order of the lineage events.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// When the number of lineage events is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of lineage events, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListLineageEvents to list the next set of lineage events.
    /// </summary>
    public string? NextToken { get; init; }
}

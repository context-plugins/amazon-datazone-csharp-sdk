using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.NotebookRuns;

/// <summary>
/// The inputs of the ListNotebookRuns operation.
/// </summary>
public sealed record ListNotebookRunsRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which to list notebook runs.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the project that owns the notebook runs.
    /// </summary>
    public required string OwningProjectIdentifier { get; init; }

    /// <summary>
    /// The identifier of the notebook to filter runs by.
    /// </summary>
    public string? NotebookIdentifier { get; init; }

    /// <summary>
    /// The status to filter notebook runs by.
    /// </summary>
    public StatusListNotebookRuns? Status { get; init; }

    /// <summary>
    /// The identifier of the schedule to filter notebook runs by.
    /// </summary>
    public string? ScheduleIdentifier { get; init; }

    /// <summary>
    /// The maximum number of notebook runs to return in a single call. When the number of notebook runs exceeds the value of MaxResults, the response contains a NextToken value.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The sort order for the results.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// When the number of notebook runs is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of notebook runs, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListNotebookRuns to list the next set of notebook runs.
    /// </summary>
    public string? NextToken { get; init; }
}

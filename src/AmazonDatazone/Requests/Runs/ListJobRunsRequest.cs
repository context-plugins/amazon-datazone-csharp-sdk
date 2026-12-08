using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Runs;

/// <summary>
/// The inputs of the ListJobRuns operation.
/// </summary>
public sealed record ListJobRunsRequest
{
    /// <summary>
    /// The ID of the domain where you want to list job runs.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the job run.
    /// </summary>
    public required string JobIdentifier { get; init; }

    /// <summary>
    /// The status of a job run.
    /// </summary>
    public StatusListJobRuns? Status { get; init; }

    /// <summary>
    /// Specifies the order in which job runs are to be sorted.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// When the number of job runs is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of job runs, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListJobRuns to list the next set of job runs.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of job runs to return in a single call to ListJobRuns. When the number of job runs to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListJobRuns to list the next set of job runs.
    /// </summary>
    public int? MaxResults { get; init; }
}

using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Runs;

/// <summary>
/// The inputs of the ListDataSourceRuns operation.
/// </summary>
public sealed record ListDataSourceRunsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which to invoke the ListDataSourceRuns action.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the data source.
    /// </summary>
    public required string DataSourceIdentifier { get; init; }

    /// <summary>
    /// The status of the data source.
    /// </summary>
    public StatusListDataSourceRuns? Status { get; init; }

    /// <summary>
    /// When the number of runs is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of runs, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListDataSourceRuns to list the next set of runs.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of runs to return in a single call to ListDataSourceRuns. When the number of runs to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListDataSourceRuns to list the next set of runs.
    /// </summary>
    public int? MaxResults { get; init; }
}

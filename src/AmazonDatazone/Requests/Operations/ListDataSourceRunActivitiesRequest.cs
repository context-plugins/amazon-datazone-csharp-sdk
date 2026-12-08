using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the ListDataSourceRunActivities operation.
/// </summary>
public sealed record ListDataSourceRunActivitiesRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which to list data source run activities.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the data source run.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The status of the data source run.
    /// </summary>
    public StatusListDataSourceRunActivities? Status { get; init; }

    /// <summary>
    /// When the number of activities is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of activities, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListDataSourceRunActivities to list the next set of activities.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of activities to return in a single call to ListDataSourceRunActivities. When the number of activities to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListDataSourceRunActivities to list the next set of activities.
    /// </summary>
    public int? MaxResults { get; init; }
}

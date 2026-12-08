using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.SubscriptionTargets;

/// <summary>
/// The inputs of the ListSubscriptionTargets operation.
/// </summary>
public sealed record ListSubscriptionTargetsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain where you want to list subscription targets.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the environment where you want to list subscription targets.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    /// <summary>
    /// Specifies the way in which the results of this action are to be sorted.
    /// </summary>
    public SortByAmazonDataZoneNotebooksApi? SortBy { get; init; }

    /// <summary>
    /// Specifies the sort order for the results of this action.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// The maximum number of subscription targets to return in a single call to ListSubscriptionTargets. When the number of subscription targets to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListSubscriptionTargets to list the next set of subscription targets.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of subscription targets is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of subscription targets, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListSubscriptionTargets to list the next set of subscription targets.
    /// </summary>
    public string? NextToken { get; init; }
}

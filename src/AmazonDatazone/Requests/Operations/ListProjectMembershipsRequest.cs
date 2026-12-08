using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the ListProjectMemberships operation.
/// </summary>
public sealed record ListProjectMembershipsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which you want to list project memberships.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the project whose memberships you want to list.
    /// </summary>
    public required string ProjectIdentifier { get; init; }

    /// <summary>
    /// The method by which you want to sort the project memberships.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// The sort order of the project memberships.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// When the number of memberships is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of memberships, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListProjectMemberships to list the next set of memberships.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of memberships to return in a single call to ListProjectMemberships. When the number of memberships to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListProjectMemberships to list the next set of memberships.
    /// </summary>
    public int? MaxResults { get; init; }
}

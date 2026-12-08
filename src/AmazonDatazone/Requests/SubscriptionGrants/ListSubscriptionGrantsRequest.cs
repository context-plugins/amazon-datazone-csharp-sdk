using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.SubscriptionGrants;

/// <summary>
/// The inputs of the ListSubscriptionGrants operation.
/// </summary>
public sealed record ListSubscriptionGrantsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the Amazon DataZone environment.
    /// </summary>
    public string? EnvironmentId { get; init; }

    /// <summary>
    /// The identifier of the subscription target.
    /// </summary>
    public string? SubscriptionTargetId { get; init; }

    /// <summary>
    /// The identifier of the subscribed listing.
    /// </summary>
    public string? SubscribedListingId { get; init; }

    /// <summary>
    /// The identifier of the subscription.
    /// </summary>
    public string? SubscriptionId { get; init; }

    /// <summary>
    /// The ID of the owning project of the subscription grants.
    /// </summary>
    public string? OwningProjectId { get; init; }

    /// <summary>
    /// The ARN of the owning IAM principal.
    /// </summary>
    public string? OwningIamPrincipalArn { get; init; }

    /// <summary>
    /// The ID of the owning user.
    /// </summary>
    public string? OwningUserId { get; init; }

    /// <summary>
    /// The ID of the owning group.
    /// </summary>
    public string? OwningGroupId { get; init; }

    /// <summary>
    /// Specifies the way of sorting the results of this action.
    /// </summary>
    public SortByAmazonDataZoneNotebooksApi? SortBy { get; init; }

    /// <summary>
    /// Specifies the sort order of this action.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// The maximum number of subscription grants to return in a single call to ListSubscriptionGrants. When the number of subscription grants to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListSubscriptionGrants to list the next set of subscription grants.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of subscription grants is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of subscription grants, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListSubscriptionGrants to list the next set of subscription grants.
    /// </summary>
    public string? NextToken { get; init; }
}

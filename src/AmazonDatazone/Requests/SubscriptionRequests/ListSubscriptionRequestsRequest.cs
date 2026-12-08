using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.SubscriptionRequests;

/// <summary>
/// The inputs of the ListSubscriptionRequests operation.
/// </summary>
public sealed record ListSubscriptionRequestsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// Specifies the status of the subscription requests. This is not a required parameter, but if not specified, by default, Amazon DataZone returns only PENDING subscription requests.
    /// </summary>
    public StatusListSubscriptionRequests? Status { get; init; }

    /// <summary>
    /// The identifier of the subscribed listing.
    /// </summary>
    public string? SubscribedListingId { get; init; }

    /// <summary>
    /// The identifier of the project for the subscription requests.
    /// </summary>
    public string? OwningProjectId { get; init; }

    /// <summary>
    /// The ARN of the owning IAM principal.
    /// </summary>
    public string? OwningIamPrincipalArn { get; init; }

    /// <summary>
    /// The identifier of the subscription request approver's project.
    /// </summary>
    public string? ApproverProjectId { get; init; }

    /// <summary>
    /// The ID of the owning user.
    /// </summary>
    public string? OwningUserId { get; init; }

    /// <summary>
    /// The ID of the owning group.
    /// </summary>
    public string? OwningGroupId { get; init; }

    /// <summary>
    /// Specifies the way to sort the results of this action.
    /// </summary>
    public SortByAmazonDataZoneNotebooksApi? SortBy { get; init; }

    /// <summary>
    /// Specifies the sort order for the results of this action.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// The maximum number of subscription requests to return in a single call to ListSubscriptionRequests. When the number of subscription requests to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListSubscriptionRequests to list the next set of subscription requests.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of subscription requests is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of subscription requests, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListSubscriptionRequests to list the next set of subscription requests.
    /// </summary>
    public string? NextToken { get; init; }
}

using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Subscriptions;

/// <summary>
/// The inputs of the ListSubscriptions operation.
/// </summary>
public sealed record ListSubscriptionsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the subscription request for the subscriptions that you want to list.
    /// </summary>
    public string? SubscriptionRequestIdentifier { get; init; }

    /// <summary>
    /// The status of the subscriptions that you want to list. This is not a required parameter, but if not provided, by default, Amazon DataZone returns only APPROVED subscriptions.
    /// </summary>
    public StatusListSubscriptions? Status { get; init; }

    /// <summary>
    /// The identifier of the subscribed listing for the subscriptions that you want to list.
    /// </summary>
    public string? SubscribedListingId { get; init; }

    /// <summary>
    /// The identifier of the owning project.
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
    /// The identifier of the project for the subscription's approver.
    /// </summary>
    public string? ApproverProjectId { get; init; }

    /// <summary>
    /// Specifies the way in which the results of this action are to be sorted.
    /// </summary>
    public SortByAmazonDataZoneNotebooksApi? SortBy { get; init; }

    /// <summary>
    /// Specifies the sort order for the results of this action.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// The maximum number of subscriptions to return in a single call to ListSubscriptions. When the number of subscriptions to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListSubscriptions to list the next set of Subscriptions.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of subscriptions is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of subscriptions, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListSubscriptions to list the next set of subscriptions.
    /// </summary>
    public string? NextToken { get; init; }
}

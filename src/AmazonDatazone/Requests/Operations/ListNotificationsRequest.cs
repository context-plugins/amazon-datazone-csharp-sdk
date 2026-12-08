using System.Collections.Generic;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the ListNotifications operation.
/// </summary>
public sealed record ListNotificationsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The type of notifications.
    /// </summary>
    public required TypeListNotifications Type { get; init; }

    /// <summary>
    /// The time after which you want to list notifications.
    /// </summary>
    public string? AfterTimestamp { get; init; }

    /// <summary>
    /// The time before which you want to list notifications.
    /// </summary>
    public string? BeforeTimestamp { get; init; }

    /// <summary>
    /// The subjects of notifications.
    /// </summary>
    public IReadOnlyList<string>? Subjects { get; init; }

    /// <summary>
    /// The task status of notifications.
    /// </summary>
    public TaskStatusEnum? TaskStatus { get; init; }

    /// <summary>
    /// The maximum number of notifications to return in a single call to ListNotifications. When the number of notifications to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListNotifications to list the next set of notifications.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of notifications is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of notifications, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListNotifications to list the next set of notifications.
    /// </summary>
    public string? NextToken { get; init; }
}

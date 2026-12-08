using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the ListLineageNodeHistory operation.
/// </summary>
public sealed record ListLineageNodeHistoryRequest
{
    /// <summary>
    /// The ID of the domain where you want to list the history of the specified data lineage node.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the data lineage node whose history you want to list.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The maximum number of history items to return in a single call to ListLineageNodeHistory. When the number of memberships to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListLineageNodeHistory to list the next set of items.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of history items is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of items, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListLineageNodeHistory to list the next set of items.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The direction of the data lineage node refers to the lineage node having neighbors in that direction. For example, if direction is UPSTREAM, the ListLineageNodeHistory API responds with historical versions with upstream neighbors only.
    /// </summary>
    public Direction? Direction { get; init; }

    /// <summary>
    /// Specifies whether the action is to return data lineage node history from the time after the event timestamp.
    /// </summary>
    public string? TimestampGte { get; init; }

    /// <summary>
    /// Specifies whether the action is to return data lineage node history from the time prior of the event timestamp.
    /// </summary>
    public string? TimestampLte { get; init; }

    /// <summary>
    /// The order by which you want data lineage node history to be sorted.
    /// </summary>
    public SortOrder? SortOrder { get; init; }
}

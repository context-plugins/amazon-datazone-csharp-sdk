using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.AccountPools;

/// <summary>
/// The inputs of the ListAccountPools operation.
/// </summary>
public sealed record ListAccountPoolsRequest
{
    /// <summary>
    /// The ID of the domain where exsting account pools are to be listed.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The name of the account pool to be listed.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The sort by mechanism in which the existing account pools are to be listed.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// The sort order in which the existing account pools are to be listed.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// When the number of account pools is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of account pools, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListAccountPools to list the next set of account pools.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of account pools to return in a single call to ListAccountPools. When the number of account pools to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListAccountPools to list the next set of account pools.
    /// </summary>
    public int? MaxResults { get; init; }
}

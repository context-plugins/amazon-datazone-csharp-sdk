using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the QueryGraph operation.
/// </summary>
public sealed record QueryGraphRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The maximum number of entities to return in a single call to QueryGraph. When the number of entities to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to QueryGraph to list the next set of entities.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of entities is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of entities, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to QueryGraph to list the next set of entities.
    /// </summary>
    public string? NextToken { get; init; }

    public V2DomainsGraphQueryRequest? Body { get; init; }
}

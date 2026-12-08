using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Domains;

/// <summary>
/// The inputs of the ListDomains operation.
/// </summary>
public sealed record ListDomainsRequest
{
    /// <summary>
    /// The status of the data source.
    /// </summary>
    public StatusListDomains? Status { get; init; }

    /// <summary>
    /// The maximum number of domains to return in a single call to ListDomains. When the number of domains to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListDomains to list the next set of domains.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of domains is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of domains, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListDomains to list the next set of domains.
    /// </summary>
    public string? NextToken { get; init; }
}

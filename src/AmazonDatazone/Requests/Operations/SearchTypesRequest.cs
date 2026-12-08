using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the SearchTypes operation.
/// </summary>
public sealed record SearchTypesRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which to invoke the SearchTypes action.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsTypesSearchRequest? Body { get; init; }
}

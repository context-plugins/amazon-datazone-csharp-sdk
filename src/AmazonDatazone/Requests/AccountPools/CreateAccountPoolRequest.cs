using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.AccountPools;

/// <summary>
/// The inputs of the CreateAccountPool operation.
/// </summary>
public sealed record CreateAccountPoolRequest
{
    /// <summary>
    /// The ID of the domain where the account pool is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsAccountPoolsRequest? Body { get; init; }
}

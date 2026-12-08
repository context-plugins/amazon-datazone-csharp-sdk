using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.AccountPools;

/// <summary>
/// The inputs of the UpdateAccountPool operation.
/// </summary>
public sealed record UpdateAccountPoolRequest
{
    /// <summary>
    /// The domain ID where the account pool that is to be updated lives.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the account pool that is to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsAccountPoolsRequestUpdateAccountPool? Body { get; init; }
}

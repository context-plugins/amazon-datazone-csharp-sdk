using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRootDomainUnitOwner operation.
/// </summary>
public sealed record UpdateRootDomainUnitOwnerRequest
{
    /// <summary>
    /// The ID of the domain where the root domain unit owner is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsRootDomainUnitOwnerRequest? Body { get; init; }
}

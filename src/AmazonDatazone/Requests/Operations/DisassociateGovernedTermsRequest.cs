using AmazonDatazone.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateGovernedTerms operation.
/// </summary>
public sealed record DisassociateGovernedTermsRequest
{
    /// <summary>
    /// The ID of the domain where you want to disassociate restricted terms from an asset.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of an asset from which you want to disassociate restricted terms.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    /// <summary>
    /// The type of the asset from which you want to disassociate restricted terms.
    /// </summary>
    public required EntityTypeAsset EntityType { get; init; }

    public V2DomainsEntitiesEntityIdentifierDisassociateGovernedTermsRequest? Body { get; init; }
}

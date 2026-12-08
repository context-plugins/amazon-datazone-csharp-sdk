using AmazonDatazone.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the AssociateGovernedTerms operation.
/// </summary>
public sealed record AssociateGovernedTermsRequest
{
    /// <summary>
    /// The ID of the domain where governed terms are to be associated with an asset.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the asset with which you want to associate a governed term.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    /// <summary>
    /// The type of the asset with which you want to associate a governed term.
    /// </summary>
    public required EntityTypeAsset EntityType { get; init; }

    public V2DomainsEntitiesEntityIdentifierAssociateGovernedTermsRequest? Body { get; init; }
}

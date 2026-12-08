using AmazonDatazone.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the AddEntityOwner operation.
/// </summary>
public sealed record AddEntityOwnerRequest
{
    /// <summary>
    /// The ID of the domain in which you want to add the entity owner.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The type of an entity.
    /// </summary>
    public required EntityTypeAmazonDataZoneOperationsApi EntityType { get; init; }

    /// <summary>
    /// The ID of the entity to which you want to add an owner.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    public V2DomainsEntitiesEntityIdentifierAddOwnerRequest? Body { get; init; }
}

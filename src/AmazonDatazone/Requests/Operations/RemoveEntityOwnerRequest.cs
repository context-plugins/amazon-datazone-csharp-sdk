using AmazonDatazone.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the RemoveEntityOwner operation.
/// </summary>
public sealed record RemoveEntityOwnerRequest
{
    /// <summary>
    /// The ID of the domain where you want to remove an owner from an entity.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The type of the entity from which you want to remove an owner.
    /// </summary>
    public required EntityTypeAmazonDataZoneOperationsApi EntityType { get; init; }

    /// <summary>
    /// The ID of the entity from which you want to remove an owner.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    public V2DomainsEntitiesEntityIdentifierRemoveOwnerRequest? Body { get; init; }
}

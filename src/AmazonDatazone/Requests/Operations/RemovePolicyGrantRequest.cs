using AmazonDatazone.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the RemovePolicyGrant operation.
/// </summary>
public sealed record RemovePolicyGrantRequest
{
    /// <summary>
    /// The ID of the domain where you want to remove a policy grant.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The type of the entity from which you want to remove a policy grant.
    /// </summary>
    public required EntityTypeEnvironmentblueprintconfiguration EntityType { get; init; }

    /// <summary>
    /// The ID of the entity from which you want to remove a policy grant.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    public V2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest? Body { get; init; }
}

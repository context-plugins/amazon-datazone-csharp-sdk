using AmazonDatazone.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the AddPolicyGrant operation.
/// </summary>
public sealed record AddPolicyGrantRequest
{
    /// <summary>
    /// The ID of the domain where you want to add a policy grant.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The type of entity (resource) to which the grant is added.
    /// </summary>
    public required EntityTypeEnvironmentblueprintconfiguration EntityType { get; init; }

    /// <summary>
    /// The ID of the entity (resource) to which you want to add a policy grant.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    public V2DomainsPoliciesManagedEntityIdentifierAddGrantRequest? Body { get; init; }
}

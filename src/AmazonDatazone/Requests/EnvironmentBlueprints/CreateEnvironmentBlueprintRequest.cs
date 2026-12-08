using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.EnvironmentBlueprints;

/// <summary>
/// The inputs of the CreateEnvironmentBlueprint operation.
/// </summary>
public sealed record CreateEnvironmentBlueprintRequest
{
    /// <summary>
    /// The identifier of the domain in which this blueprint is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsEnvironmentBlueprintsRequest? Body { get; init; }
}

using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.EnvironmentBlueprints;

/// <summary>
/// The inputs of the UpdateEnvironmentBlueprint operation.
/// </summary>
public sealed record UpdateEnvironmentBlueprintRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which an environment blueprint is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the environment blueprint to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint? Body { get; init; }
}

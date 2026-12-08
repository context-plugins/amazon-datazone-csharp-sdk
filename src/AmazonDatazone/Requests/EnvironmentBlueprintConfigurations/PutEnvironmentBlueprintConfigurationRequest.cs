using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.EnvironmentBlueprintConfigurations;

/// <summary>
/// The inputs of the PutEnvironmentBlueprintConfiguration operation.
/// </summary>
public sealed record PutEnvironmentBlueprintConfigurationRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the environment blueprint.
    /// </summary>
    public required string EnvironmentBlueprintIdentifier { get; init; }

    public V2DomainsEnvironmentBlueprintConfigurationsRequest? Body { get; init; }
}

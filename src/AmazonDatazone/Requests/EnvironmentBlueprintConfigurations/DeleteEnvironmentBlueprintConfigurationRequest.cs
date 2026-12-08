namespace AmazonDatazone.Requests.EnvironmentBlueprintConfigurations;

/// <summary>
/// The inputs of the DeleteEnvironmentBlueprintConfiguration operation.
/// </summary>
public sealed record DeleteEnvironmentBlueprintConfigurationRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the blueprint configuration is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the blueprint the configuration of which is deleted.
    /// </summary>
    public required string EnvironmentBlueprintIdentifier { get; init; }
}

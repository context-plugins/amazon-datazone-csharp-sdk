namespace AmazonDatazone.Requests.EnvironmentBlueprintConfigurations;

/// <summary>
/// The inputs of the GetEnvironmentBlueprintConfiguration operation.
/// </summary>
public sealed record GetEnvironmentBlueprintConfigurationRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain where this blueprint exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// He ID of the blueprint.
    /// </summary>
    public required string EnvironmentBlueprintIdentifier { get; init; }
}

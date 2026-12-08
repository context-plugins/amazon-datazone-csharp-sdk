namespace AmazonDatazone.Requests.EnvironmentBlueprints;

/// <summary>
/// The inputs of the GetEnvironmentBlueprint operation.
/// </summary>
public sealed record GetEnvironmentBlueprintRequest
{
    /// <summary>
    /// The identifier of the domain in which this blueprint exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of this Amazon DataZone blueprint.
    /// </summary>
    public required string Identifier { get; init; }
}

namespace AmazonDatazone.Requests.EnvironmentBlueprints;

/// <summary>
/// The inputs of the DeleteEnvironmentBlueprint operation.
/// </summary>
public sealed record DeleteEnvironmentBlueprintRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the blueprint is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the blueprint that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}

namespace AmazonDatazone.Requests.Actions;

/// <summary>
/// The inputs of the GetEnvironmentAction operation.
/// </summary>
public sealed record GetEnvironmentActionRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the GetEnvironmentAction API is invoked.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The environment ID of the environment action.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment action
    /// </summary>
    public required string Identifier { get; init; }
}

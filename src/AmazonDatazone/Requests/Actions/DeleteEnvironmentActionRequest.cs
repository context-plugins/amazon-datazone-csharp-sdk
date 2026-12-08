namespace AmazonDatazone.Requests.Actions;

/// <summary>
/// The inputs of the DeleteEnvironmentAction operation.
/// </summary>
public sealed record DeleteEnvironmentActionRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which an environment action is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment where an environment action is deleted.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment action that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}

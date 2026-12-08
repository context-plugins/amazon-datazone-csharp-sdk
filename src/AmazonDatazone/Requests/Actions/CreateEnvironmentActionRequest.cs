using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Actions;

/// <summary>
/// The inputs of the CreateEnvironmentAction operation.
/// </summary>
public sealed record CreateEnvironmentActionRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the environment action is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment in which the environment action is created.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    public V2DomainsEnvironmentsActionsRequest? Body { get; init; }
}

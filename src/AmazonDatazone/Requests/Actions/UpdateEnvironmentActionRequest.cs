using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Actions;

/// <summary>
/// The inputs of the UpdateEnvironmentAction operation.
/// </summary>
public sealed record UpdateEnvironmentActionRequest
{
    /// <summary>
    /// The domain ID of the environment action.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The environment ID of the environment action.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment action.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsEnvironmentsActionsIdentifierRequest? Body { get; init; }
}

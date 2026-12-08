using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Environments;

/// <summary>
/// The inputs of the CreateEnvironment operation.
/// </summary>
public sealed record CreateEnvironmentRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which the environment is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsEnvironmentsRequest? Body { get; init; }
}

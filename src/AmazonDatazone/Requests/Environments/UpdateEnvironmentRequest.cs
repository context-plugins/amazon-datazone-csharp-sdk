using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Environments;

/// <summary>
/// The inputs of the UpdateEnvironment operation.
/// </summary>
public sealed record UpdateEnvironmentRequest
{
    /// <summary>
    /// The identifier of the domain in which the environment is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the environment that is to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsEnvironmentsRequestUpdateEnvironment? Body { get; init; }
}

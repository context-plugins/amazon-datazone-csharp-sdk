using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.EnvironmentProfiles;

/// <summary>
/// The inputs of the UpdateEnvironmentProfile operation.
/// </summary>
public sealed record UpdateEnvironmentProfileRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which an environment profile is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the environment profile that is to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsEnvironmentProfilesRequestUpdateEnvironmentProfile? Body { get; init; }
}

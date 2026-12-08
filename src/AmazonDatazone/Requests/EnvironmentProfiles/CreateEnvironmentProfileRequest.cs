using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.EnvironmentProfiles;

/// <summary>
/// The inputs of the CreateEnvironmentProfile operation.
/// </summary>
public sealed record CreateEnvironmentProfileRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this environment profile is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsEnvironmentProfilesRequest? Body { get; init; }
}

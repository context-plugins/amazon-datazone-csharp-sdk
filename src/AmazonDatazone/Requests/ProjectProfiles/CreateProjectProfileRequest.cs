using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.ProjectProfiles;

/// <summary>
/// The inputs of the CreateProjectProfile operation.
/// </summary>
public sealed record CreateProjectProfileRequest
{
    /// <summary>
    /// A domain ID of the project profile.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsProjectProfilesRequest? Body { get; init; }
}

using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.ProjectProfiles;

/// <summary>
/// The inputs of the UpdateProjectProfile operation.
/// </summary>
public sealed record UpdateProjectProfileRequest
{
    /// <summary>
    /// The ID of the domain where a project profile is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of a project profile that is to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsProjectProfilesRequestUpdateProjectProfile? Body { get; init; }
}

using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.GroupProfiles;

/// <summary>
/// The inputs of the CreateGroupProfile operation.
/// </summary>
public sealed record CreateGroupProfileRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which the group profile is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsGroupProfilesRequest? Body { get; init; }
}

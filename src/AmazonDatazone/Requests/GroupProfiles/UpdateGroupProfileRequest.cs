using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.GroupProfiles;

/// <summary>
/// The inputs of the UpdateGroupProfile operation.
/// </summary>
public sealed record UpdateGroupProfileRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a group profile is updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the group profile that is updated.
    /// </summary>
    public required string GroupIdentifier { get; init; }

    public V2DomainsGroupProfilesRequestUpdateGroupProfile? Body { get; init; }
}

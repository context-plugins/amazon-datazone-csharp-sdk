using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the SearchUserProfiles operation.
/// </summary>
public sealed record SearchUserProfilesRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which you want to search user profiles.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsSearchUserProfilesRequest? Body { get; init; }
}

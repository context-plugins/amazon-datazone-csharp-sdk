using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.UserProfiles;

/// <summary>
/// The inputs of the UpdateUserProfile operation.
/// </summary>
public sealed record UpdateUserProfileRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a user profile is updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the user whose user profile is to be updated.
    /// </summary>
    public required string UserIdentifier { get; init; }

    public V2DomainsUserProfilesRequestUpdateUserProfile? Body { get; init; }
}

using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.UserProfiles;

/// <summary>
/// The inputs of the CreateUserProfile operation.
/// </summary>
public sealed record CreateUserProfileRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a user profile is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsUserProfilesRequest? Body { get; init; }
}

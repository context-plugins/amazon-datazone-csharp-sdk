using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.UserProfiles;

/// <summary>
/// The inputs of the GetUserProfile operation.
/// </summary>
public sealed record GetUserProfileRequest
{
    /// <summary>
    /// the ID of the Amazon DataZone domain the data portal of which you want to get.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the user for which you want to get the user profile.
    /// </summary>
    public required string UserIdentifier { get; init; }

    /// <summary>
    /// The type of the user profile.
    /// </summary>
    public TypeGetUserProfile? Type { get; init; }

    /// <summary>
    /// The session name for IAM role sessions.
    /// </summary>
    public string? SessionName { get; init; }
}

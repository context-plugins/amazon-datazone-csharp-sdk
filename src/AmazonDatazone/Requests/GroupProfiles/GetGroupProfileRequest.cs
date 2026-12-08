namespace AmazonDatazone.Requests.GroupProfiles;

/// <summary>
/// The inputs of the GetGroupProfile operation.
/// </summary>
public sealed record GetGroupProfileRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which the group profile exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the group profile.
    /// </summary>
    public required string GroupIdentifier { get; init; }
}

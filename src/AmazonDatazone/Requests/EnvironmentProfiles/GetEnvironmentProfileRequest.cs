namespace AmazonDatazone.Requests.EnvironmentProfiles;

/// <summary>
/// The inputs of the GetEnvironmentProfile operation.
/// </summary>
public sealed record GetEnvironmentProfileRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this environment profile exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment profile.
    /// </summary>
    public required string Identifier { get; init; }
}

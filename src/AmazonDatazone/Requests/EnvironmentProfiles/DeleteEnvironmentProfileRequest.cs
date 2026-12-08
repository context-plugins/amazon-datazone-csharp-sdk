namespace AmazonDatazone.Requests.EnvironmentProfiles;

/// <summary>
/// The inputs of the DeleteEnvironmentProfile operation.
/// </summary>
public sealed record DeleteEnvironmentProfileRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the environment profile is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment profile that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}

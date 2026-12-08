namespace AmazonDatazone.Requests.ProjectProfiles;

/// <summary>
/// The inputs of the GetProjectProfile operation.
/// </summary>
public sealed record GetProjectProfileRequest
{
    /// <summary>
    /// The ID of the domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the project profile.
    /// </summary>
    public required string Identifier { get; init; }
}

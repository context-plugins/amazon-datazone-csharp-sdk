namespace AmazonDatazone.Requests.ProjectProfiles;

/// <summary>
/// The inputs of the DeleteProjectProfile operation.
/// </summary>
public sealed record DeleteProjectProfileRequest
{
    /// <summary>
    /// The ID of the domain where a project profile is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the project profile that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}

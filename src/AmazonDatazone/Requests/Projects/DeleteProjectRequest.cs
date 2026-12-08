namespace AmazonDatazone.Requests.Projects;

/// <summary>
/// The inputs of the DeleteProject operation.
/// </summary>
public sealed record DeleteProjectRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the project is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the project that is to be deleted.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// Specifies the optional flag to delete all child entities within the project.
    /// </summary>
    public bool? SkipDeletionCheck { get; init; }
}

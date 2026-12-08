namespace AmazonDatazone.Requests.Projects;

/// <summary>
/// The inputs of the GetProject operation.
/// </summary>
public sealed record GetProjectRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the project exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the project.
    /// </summary>
    public required string Identifier { get; init; }
}

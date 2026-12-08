using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Projects;

/// <summary>
/// The inputs of the UpdateProject operation.
/// </summary>
public sealed record UpdateProjectRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain where a project is being updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the project that is to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsProjectsRequestUpdateProject? Body { get; init; }
}

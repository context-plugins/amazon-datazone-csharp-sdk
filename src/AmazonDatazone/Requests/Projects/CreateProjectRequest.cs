using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Projects;

/// <summary>
/// The inputs of the CreateProject operation.
/// </summary>
public sealed record CreateProjectRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this project is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsProjectsRequest? Body { get; init; }
}

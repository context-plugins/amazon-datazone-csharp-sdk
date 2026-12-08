using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the CreateProjectMembership operation.
/// </summary>
public sealed record CreateProjectMembershipRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which project membership is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the project for which this project membership was created.
    /// </summary>
    public required string ProjectIdentifier { get; init; }

    public V2DomainsProjectsCreateMembershipRequest? Body { get; init; }
}

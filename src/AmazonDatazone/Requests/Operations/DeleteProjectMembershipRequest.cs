using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the DeleteProjectMembership operation.
/// </summary>
public sealed record DeleteProjectMembershipRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain where project membership is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the Amazon DataZone project the membership to which is deleted.
    /// </summary>
    public required string ProjectIdentifier { get; init; }

    public V2DomainsProjectsDeleteMembershipRequest? Body { get; init; }
}

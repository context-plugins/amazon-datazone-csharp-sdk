using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Designations;

/// <summary>
/// The inputs of the UpdateDesignation operation.
/// </summary>
public sealed record UpdateDesignationRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain that contains the designation to update.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The unique ID of the designation to update.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsDesignationsRequestUpdateDesignation? Body { get; init; }
}

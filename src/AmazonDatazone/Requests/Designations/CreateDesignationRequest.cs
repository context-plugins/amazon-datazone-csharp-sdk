using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Designations;

/// <summary>
/// The inputs of the CreateDesignation operation.
/// </summary>
public sealed record CreateDesignationRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which the designation is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsDesignationsRequest? Body { get; init; }
}

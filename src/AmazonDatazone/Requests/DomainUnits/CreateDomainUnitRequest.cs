using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.DomainUnits;

/// <summary>
/// The inputs of the CreateDomainUnit operation.
/// </summary>
public sealed record CreateDomainUnitRequest
{
    /// <summary>
    /// The ID of the domain where you want to crate a domain unit.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsDomainUnitsRequest? Body { get; init; }
}

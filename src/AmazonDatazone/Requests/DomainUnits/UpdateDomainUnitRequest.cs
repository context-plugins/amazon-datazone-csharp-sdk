using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.DomainUnits;

/// <summary>
/// The inputs of the UpdateDomainUnit operation.
/// </summary>
public sealed record UpdateDomainUnitRequest
{
    /// <summary>
    /// The ID of the domain where you want to update a domain unit.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the domain unit that you want to update.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsDomainUnitsRequestUpdateDomainUnit? Body { get; init; }
}

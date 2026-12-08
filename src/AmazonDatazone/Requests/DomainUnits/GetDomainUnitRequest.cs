namespace AmazonDatazone.Requests.DomainUnits;

/// <summary>
/// The inputs of the GetDomainUnit operation.
/// </summary>
public sealed record GetDomainUnitRequest
{
    /// <summary>
    /// The ID of the domain where you want to get a domain unit.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the domain unit that you want to get.
    /// </summary>
    public required string Identifier { get; init; }
}

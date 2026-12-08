namespace AmazonDatazone.Requests.DomainUnits;

/// <summary>
/// The inputs of the DeleteDomainUnit operation.
/// </summary>
public sealed record DeleteDomainUnitRequest
{
    /// <summary>
    /// The ID of the domain where you want to delete a domain unit.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the domain unit that you want to delete.
    /// </summary>
    public required string Identifier { get; init; }
}

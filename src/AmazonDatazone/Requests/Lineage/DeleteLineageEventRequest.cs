namespace AmazonDatazone.Requests.Lineage;

/// <summary>
/// The inputs of the DeleteLineageEvent operation.
/// </summary>
public sealed record DeleteLineageEventRequest
{
    /// <summary>
    /// The ID of the domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the lineage event.
    /// </summary>
    public required string Identifier { get; init; }
}

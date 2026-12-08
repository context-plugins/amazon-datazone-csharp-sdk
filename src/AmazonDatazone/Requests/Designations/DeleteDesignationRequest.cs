namespace AmazonDatazone.Requests.Designations;

/// <summary>
/// The inputs of the DeleteDesignation operation.
/// </summary>
public sealed record DeleteDesignationRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain that contains the designation to delete.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The unique ID of the designation to delete.
    /// </summary>
    public required string Identifier { get; init; }
}

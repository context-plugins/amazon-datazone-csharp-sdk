namespace AmazonDatazone.Requests.Designations;

/// <summary>
/// The inputs of the GetDesignation operation.
/// </summary>
public sealed record GetDesignationRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain that contains the designation.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The unique ID of the designation to retrieve.
    /// </summary>
    public required string Identifier { get; init; }
}

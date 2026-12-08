namespace AmazonDatazone.Requests.Domains;

/// <summary>
/// The inputs of the GetDomain operation.
/// </summary>
public sealed record GetDomainRequest
{
    /// <summary>
    /// The identifier of the specified Amazon DataZone domain.
    /// </summary>
    public required string Identifier { get; init; }
}

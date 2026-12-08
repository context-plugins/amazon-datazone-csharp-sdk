namespace AmazonDatazone.Requests.Lineage;

/// <summary>
/// The inputs of the PostLineageEvent operation.
/// </summary>
public sealed record PostLineageEventRequest
{
    /// <summary>
    /// The ID of the domain where you want to post a data lineage event.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }

    public string? Body { get; init; }
}

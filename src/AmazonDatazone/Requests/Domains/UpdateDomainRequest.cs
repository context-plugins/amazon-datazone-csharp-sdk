using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Domains;

/// <summary>
/// The inputs of the UpdateDomain operation.
/// </summary>
public sealed record UpdateDomainRequest
{
    /// <summary>
    /// The ID of the Amazon Web Services domain that is to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }

    public V2DomainsRequestUpdateDomain? Body { get; init; }
}

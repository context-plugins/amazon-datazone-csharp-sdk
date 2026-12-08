using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Domains;

/// <summary>
/// The inputs of the CreateDomain operation.
/// </summary>
public sealed record CreateDomainRequest
{
    public V2DomainsRequest? Body { get; init; }
}

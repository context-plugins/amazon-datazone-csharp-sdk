using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Connections;

/// <summary>
/// The inputs of the CreateConnection operation.
/// </summary>
public sealed record CreateConnectionRequest
{
    /// <summary>
    /// The ID of the domain where the connection is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsConnectionsRequest? Body { get; init; }
}

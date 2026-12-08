using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Connections;

/// <summary>
/// The inputs of the UpdateConnection operation.
/// </summary>
public sealed record UpdateConnectionRequest
{
    /// <summary>
    /// The ID of the domain where a connection is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the connection to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsConnectionsRequestUpdateConnection? Body { get; init; }
}

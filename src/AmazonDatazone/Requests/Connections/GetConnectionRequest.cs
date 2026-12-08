namespace AmazonDatazone.Requests.Connections;

/// <summary>
/// The inputs of the GetConnection operation.
/// </summary>
public sealed record GetConnectionRequest
{
    /// <summary>
    /// The ID of the domain where we get the connection.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The connection ID.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// Specifies whether a connection has a secret.
    /// </summary>
    public bool? WithSecret { get; init; }
}

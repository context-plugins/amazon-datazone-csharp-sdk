namespace AmazonDatazone.Requests.Connections;

/// <summary>
/// The inputs of the DeleteConnection operation.
/// </summary>
public sealed record DeleteConnectionRequest
{
    /// <summary>
    /// The ID of the domain where the connection is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the connection that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}

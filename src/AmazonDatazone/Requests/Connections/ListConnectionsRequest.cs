using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Connections;

/// <summary>
/// The inputs of the ListConnections operation.
/// </summary>
public sealed record ListConnectionsRequest
{
    /// <summary>
    /// The ID of the domain where you want to list connections.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The maximum number of connections to return in a single call to ListConnections. When the number of connections to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListConnections to list the next set of connections.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of connections is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of connections, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListConnections to list the next set of connections.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Specifies how you want to sort the listed connections.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// Specifies the sort order for the listed connections.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// The name of the connection.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The ID of the environment where you want to list connections.
    /// </summary>
    public string? EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The ID of the project where you want to list connections.
    /// </summary>
    public string? ProjectIdentifier { get; init; }

    /// <summary>
    /// The type of connection.
    /// </summary>
    public TypeListConnections? Type { get; init; }

    /// <summary>
    /// The scope of the connection.
    /// </summary>
    public ScopeListConnections? Scope { get; init; }
}

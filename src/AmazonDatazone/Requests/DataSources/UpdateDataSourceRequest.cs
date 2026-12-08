using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.DataSources;

/// <summary>
/// The inputs of the UpdateDataSource operation.
/// </summary>
public sealed record UpdateDataSourceRequest
{
    /// <summary>
    /// The identifier of the domain in which to update a data source.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the data source to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsDataSourcesRequestUpdateDataSource? Body { get; init; }
}

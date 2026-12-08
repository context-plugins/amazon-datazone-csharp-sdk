using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.DataSources;

/// <summary>
/// The inputs of the CreateDataSource operation.
/// </summary>
public sealed record CreateDataSourceRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain where the data source is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsDataSourcesRequest? Body { get; init; }
}

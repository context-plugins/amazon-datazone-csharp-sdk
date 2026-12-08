using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Runs;

/// <summary>
/// The inputs of the StartDataSourceRun operation.
/// </summary>
public sealed record StartDataSourceRunRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which to start a data source run.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the data source.
    /// </summary>
    public required string DataSourceIdentifier { get; init; }

    public V2DomainsDataSourcesRunsRequest? Body { get; init; }
}

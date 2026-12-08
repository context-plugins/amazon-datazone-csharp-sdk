using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.DataSources;

/// <summary>
/// The inputs of the ListDataSources operation.
/// </summary>
public sealed record ListDataSourcesRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which to list the data sources.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the project in which to list data sources.
    /// </summary>
    public required string ProjectIdentifier { get; init; }

    /// <summary>
    /// The identifier of the environment in which to list the data sources.
    /// </summary>
    public string? EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The ID of the connection.
    /// </summary>
    public string? ConnectionIdentifier { get; init; }

    /// <summary>
    /// The type of the data source.
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// The status of the data source.
    /// </summary>
    public StatusListDataSources? Status { get; init; }

    /// <summary>
    /// The name of the data source.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// When the number of data sources is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of data sources, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListDataSources to list the next set of data sources.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of data sources to return in a single call to ListDataSources. When the number of data sources to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListDataSources to list the next set of data sources.
    /// </summary>
    public int? MaxResults { get; init; }
}

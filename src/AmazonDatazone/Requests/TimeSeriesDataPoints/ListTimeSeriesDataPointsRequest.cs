using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.TimeSeriesDataPoints;

/// <summary>
/// The inputs of the ListTimeSeriesDataPoints operation.
/// </summary>
public sealed record ListTimeSeriesDataPointsRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain that houses the assets for which you want to list time series data points.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the asset for which you want to list data points.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    /// <summary>
    /// The type of the asset for which you want to list data points.
    /// </summary>
    public required EntityTypeVariantEbmuhk EntityType { get; init; }

    /// <summary>
    /// The name of the time series data points form.
    /// </summary>
    public required string FormName { get; init; }

    /// <summary>
    /// The timestamp at which the data points that you want to list started.
    /// </summary>
    public string? StartedAt { get; init; }

    /// <summary>
    /// The timestamp at which the data points that you wanted to list ended.
    /// </summary>
    public string? EndedAt { get; init; }

    /// <summary>
    /// When the number of data points is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of data points, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListTimeSeriesDataPoints to list the next set of data points.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of data points to return in a single call to ListTimeSeriesDataPoints. When the number of data points to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListTimeSeriesDataPoints to list the next set of data points.
    /// </summary>
    public int? MaxResults { get; init; }
}

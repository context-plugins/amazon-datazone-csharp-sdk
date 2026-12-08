using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.TimeSeriesDataPoints;

/// <summary>
/// The inputs of the GetTimeSeriesDataPoint operation.
/// </summary>
public sealed record GetTimeSeriesDataPointRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain that houses the asset for which you want to get the data point.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the asset for which you want to get the data point.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    /// <summary>
    /// The type of the asset for which you want to get the data point.
    /// </summary>
    public required EntityTypeVariantEbmuhk EntityType { get; init; }

    /// <summary>
    /// The ID of the data point that you want to get.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The name of the time series form that houses the data point that you want to get.
    /// </summary>
    public required string FormName { get; init; }
}

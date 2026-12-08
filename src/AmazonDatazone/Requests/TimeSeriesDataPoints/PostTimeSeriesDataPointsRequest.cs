using AmazonDatazone.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.TimeSeriesDataPoints;

/// <summary>
/// The inputs of the PostTimeSeriesDataPoints operation.
/// </summary>
public sealed record PostTimeSeriesDataPointsRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which you want to post time series data points.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the asset for which you want to post time series data points.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    /// <summary>
    /// The type of the asset for which you want to post data points.
    /// </summary>
    public required EntityTypeVariantEbmuhk EntityType { get; init; }

    public V2DomainsEntitiesEntityIdentifierTimeSeriesDataPointsRequest? Body { get; init; }
}

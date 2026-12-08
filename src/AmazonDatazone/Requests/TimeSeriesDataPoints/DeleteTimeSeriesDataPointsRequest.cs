using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.TimeSeriesDataPoints;

/// <summary>
/// The inputs of the DeleteTimeSeriesDataPoints operation.
/// </summary>
public sealed record DeleteTimeSeriesDataPointsRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain that houses the asset for which you want to delete a time series form.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the asset for which you want to delete a time series form.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    /// <summary>
    /// The type of the asset for which you want to delete a time series form.
    /// </summary>
    public required EntityTypeVariantEbmuhk EntityType { get; init; }

    /// <summary>
    /// The name of the time series form that you want to delete.
    /// </summary>
    public required string FormName { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request. This field is automatically populated if not provided.
    /// </summary>
    public string? ClientToken { get; init; }
}

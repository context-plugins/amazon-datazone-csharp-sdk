using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Filters;

/// <summary>
/// The inputs of the ListAssetFilters operation.
/// </summary>
public sealed record ListAssetFiltersRequest
{
    /// <summary>
    /// The ID of the domain where you want to list asset filters.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the data asset.
    /// </summary>
    public required string AssetIdentifier { get; init; }

    /// <summary>
    /// The status of the asset filter.
    /// </summary>
    public StatusListAssetFilters? Status { get; init; }

    /// <summary>
    /// When the number of asset filters is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of asset filters, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListAssetFilters to list the next set of asset filters.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of asset filters to return in a single call to ListAssetFilters. When the number of asset filters to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListAssetFilters to list the next set of asset filters.
    /// </summary>
    public int? MaxResults { get; init; }
}

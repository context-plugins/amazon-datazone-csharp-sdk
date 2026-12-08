using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Notebooks;

/// <summary>
/// The inputs of the ListNotebooks operation.
/// </summary>
public sealed record ListNotebooksRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which to list notebooks.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the project that owns the notebooks.
    /// </summary>
    public required string OwningProjectIdentifier { get; init; }

    /// <summary>
    /// The maximum number of notebooks to return in a single call. When the number of notebooks exceeds the value of MaxResults, the response contains a NextToken value.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The sort order for the results.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// The field to sort the results by.
    /// </summary>
    public SortByAmazonDataZoneNotebooksApi? SortBy { get; init; }

    /// <summary>
    /// The status to filter notebooks by.
    /// </summary>
    public StatusListNotebooks? Status { get; init; }

    /// <summary>
    /// The type to filter notebooks by.
    /// </summary>
    public TypeListNotebooks? Type { get; init; }

    /// <summary>
    /// When the number of notebooks is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of notebooks, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListNotebooks to list the next set of notebooks.
    /// </summary>
    public string? NextToken { get; init; }
}

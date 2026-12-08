namespace AmazonDatazone.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The ARN of the resource whose tags you want to list.
    /// </summary>
    public required string ResourceArn { get; init; }
}

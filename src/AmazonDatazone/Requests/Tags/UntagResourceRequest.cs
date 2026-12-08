using System.Collections.Generic;

namespace AmazonDatazone.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the resource to be untagged in Amazon DataZone.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// Specifies the tag keys for the UntagResource action.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}

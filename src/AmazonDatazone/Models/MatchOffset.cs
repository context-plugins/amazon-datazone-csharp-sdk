using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record MatchOffset
{
    /// <summary>
    /// The 0-indexed number indicating the start position (inclusive) of a matched term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startOffset")]
    public int? StartOffset { get; init; }

    /// <summary>
    /// The 0-indexed number indicating the end position (exclusive) of a matched term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endOffset")]
    public int? EndOffset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

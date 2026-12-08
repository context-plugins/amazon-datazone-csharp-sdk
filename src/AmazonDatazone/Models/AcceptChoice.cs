using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AcceptChoice
{
    /// <summary>
    /// Specifies the target (for example, a column name) where a prediction can be accepted.
    /// </summary>
    [JsonPropertyName("predictionTarget")]
    public required string PredictionTarget
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the prediction (aka, the automatically generated piece of metadata) that can be accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("predictionChoice")]
    public int? PredictionChoice { get; init; }

    /// <summary>
    /// The edit of the prediction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("editedValue")]
    public string? EditedValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

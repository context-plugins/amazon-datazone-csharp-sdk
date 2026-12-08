using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record PredictionConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessNameGeneration")]
    public BusinessNameGenerationConfiguration? BusinessNameGeneration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

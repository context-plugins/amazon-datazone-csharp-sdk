using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record RecommendationConfiguration
{
    /// <summary>
    /// Specifies whether automatic business name generation is to be enabled or not as part of the recommendation configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableBusinessNameGeneration")]
    public bool? EnableBusinessNameGeneration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

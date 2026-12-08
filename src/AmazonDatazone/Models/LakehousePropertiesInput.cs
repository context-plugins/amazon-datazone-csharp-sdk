using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record LakehousePropertiesInput
{
    /// <summary>
    /// Specifies whether to enable Glue lineage sync for tables managed by Glue crawlers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueLineageSyncEnabled")]
    public bool? GlueLineageSyncEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

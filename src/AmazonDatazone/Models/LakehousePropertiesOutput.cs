using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record LakehousePropertiesOutput
{
    /// <summary>
    /// Specifies whether Glue lineage sync is enabled for tables managed by Glue crawlers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueLineageSyncEnabled")]
    public bool? GlueLineageSyncEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

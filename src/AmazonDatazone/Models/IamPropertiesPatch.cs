using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record IamPropertiesPatch
{
    /// <summary>
    /// Specifies whether Amazon Web Services Glue lineage sync is enabled for a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueLineageSyncEnabled")]
    public bool? GlueLineageSyncEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

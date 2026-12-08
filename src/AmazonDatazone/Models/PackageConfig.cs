using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record PackageConfig
{
    /// <summary>
    /// The package manager for the notebook run environment. The default value is UV.
    /// </summary>
    [JsonPropertyName("packageManager")]
    public string PackageManager { get; } = "UV";

    /// <summary>
    /// The package specification content for the notebook run environment. The maximum length is 10240 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageSpecification")]
    public string? PackageSpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

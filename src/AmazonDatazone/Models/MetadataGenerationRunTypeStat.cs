using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record MetadataGenerationRunTypeStat
{
    /// <summary>
    /// The type of the metadata generation run type statistics.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeMetadataGenerationRunTypeStat Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the metadata generation run type statistics.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusMetadataGenerationRunTypeStat Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error message displayed if the action fails to run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

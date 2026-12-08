using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record DeleteProgress
{
    /// <summary>
    /// The number of projects that Amazon DataZone successfully deleted during the domain deletion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successfullyDeletedProjectCount")]
    public int? SuccessfullyDeletedProjectCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record HyperPodPropertiesOutput
{
    /// <summary>
    /// The cluster name the hyper pod properties.
    /// </summary>
    [JsonPropertyName("clusterName")]
    public required string ClusterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The cluster ARN of the hyper pod properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The orchestrator of the hyper pod properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orchestrator")]
    public Orchestrator? Orchestrator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

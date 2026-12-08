using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record OpenLineageRunEventSummary
{
    /// <summary>
    /// The event type of the open lineage run event summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventType")]
    public EventType? EventType { get; init; }

    /// <summary>
    /// The runID of the open lineage run event summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runId")]
    public string? RunId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("job")]
    public NameIdentifier? Job { get; init; }

    /// <summary>
    /// The inputs of the open lineage run event summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputs")]
    public IReadOnlyList<NameIdentifier>? Inputs { get; init; }

    /// <summary>
    /// The outputs of the open lineage run event summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputs")]
    public IReadOnlyList<NameIdentifier>? Outputs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpenLineageRunEventSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventType.ValueEquals(other.EventType)
            && RunId.ValueEquals(other.RunId)
            && Job.ValueEquals(other.Job)
            && Inputs.ValueEquals(other.Inputs)
            && Outputs.ValueEquals(other.Outputs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventType);
        hash.AddValue(RunId);
        hash.AddValue(Job);
        hash.AddValue(Inputs);
        hash.AddValue(Outputs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

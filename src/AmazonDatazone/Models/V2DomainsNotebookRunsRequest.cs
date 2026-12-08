using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsNotebookRunsRequest
{
    /// <summary>
    /// The identifier of the project that owns the notebook run.
    /// </summary>
    [JsonPropertyName("owningProjectIdentifier")]
    public required string OwningProjectIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the notebook to run.
    /// </summary>
    [JsonPropertyName("notebookIdentifier")]
    public required string NotebookIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the schedule associated with the notebook run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleIdentifier")]
    public string? ScheduleIdentifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeConfiguration")]
    public ComputeConfig? ComputeConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfig? NetworkConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutConfiguration")]
    public TimeoutConfig? TimeoutConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationConfiguration")]
    public NotificationConfig? NotificationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerSource")]
    public TriggerSource? TriggerSource { get; init; }

    /// <summary>
    /// The metadata for the notebook run, specified as key-value pairs. You can specify up to 50 entries, with keys up to 128 characters and values up to 1024 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The sensitive parameters for the notebook run, specified as key-value pairs. You can specify up to 50 entries, with keys up to 128 characters and values up to 1024 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request. This field is automatically populated if not provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsNotebookRunsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwningProjectIdentifier.ValueEquals(other.OwningProjectIdentifier)
            && NotebookIdentifier.ValueEquals(other.NotebookIdentifier)
            && ScheduleIdentifier.ValueEquals(other.ScheduleIdentifier)
            && ComputeConfiguration.ValueEquals(other.ComputeConfiguration)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && TimeoutConfiguration.ValueEquals(other.TimeoutConfiguration)
            && NotificationConfiguration.ValueEquals(other.NotificationConfiguration)
            && TriggerSource.ValueEquals(other.TriggerSource)
            && Metadata.ValueEquals(other.Metadata)
            && Parameters.ValueEquals(other.Parameters)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwningProjectIdentifier);
        hash.AddValue(NotebookIdentifier);
        hash.AddValue(ScheduleIdentifier);
        hash.AddValue(ComputeConfiguration);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(TimeoutConfiguration);
        hash.AddValue(NotificationConfiguration);
        hash.AddValue(TriggerSource);
        hash.AddValue(Metadata);
        hash.AddValue(Parameters);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

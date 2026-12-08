using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record Deployment
{
    /// <summary>
    /// The identifier of the last deployment of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentId")]
    public string? DeploymentId { get; init; }

    /// <summary>
    /// The type of the last deployment of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentType")]
    public DeploymentType? DeploymentType { get; init; }

    /// <summary>
    /// The status of the last deployment of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentStatus")]
    public DeploymentStatus? DeploymentStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public EnvironmentError? FailureReason { get; init; }

    /// <summary>
    /// The messages of the last deployment of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messages")]
    public IReadOnlyList<string>? Messages { get; init; }

    /// <summary>
    /// Specifies whether the last deployment of the environment is complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isDeploymentComplete")]
    public bool? IsDeploymentComplete { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Deployment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeploymentId.ValueEquals(other.DeploymentId)
            && DeploymentType.ValueEquals(other.DeploymentType)
            && DeploymentStatus.ValueEquals(other.DeploymentStatus)
            && FailureReason.ValueEquals(other.FailureReason)
            && Messages.ValueEquals(other.Messages)
            && IsDeploymentComplete.ValueEquals(other.IsDeploymentComplete)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeploymentId);
        hash.AddValue(DeploymentType);
        hash.AddValue(DeploymentStatus);
        hash.AddValue(FailureReason);
        hash.AddValue(Messages);
        hash.AddValue(IsDeploymentComplete);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

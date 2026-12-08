using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsSubscriptionGrantsStatusAssetIdentifierRequest
{
    /// <summary>
    /// The status to be updated as part of the UpdateSubscriptionGrantStatus action.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusV2DomainsSubscriptionGrantsStatusAssetIdentifierRequest Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureCause")]
    public FailureCause? FailureCause { get; init; }

    /// <summary>
    /// The target name to be updated as part of the UpdateSubscriptionGrantStatus action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetName")]
    public string? TargetName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

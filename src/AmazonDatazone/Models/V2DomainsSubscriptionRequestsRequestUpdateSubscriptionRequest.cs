using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsSubscriptionRequestsRequestUpdateSubscriptionRequest
{
    /// <summary>
    /// The reason for the UpdateSubscriptionRequest action.
    /// </summary>
    [JsonPropertyName("requestReason")]
    public required string RequestReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

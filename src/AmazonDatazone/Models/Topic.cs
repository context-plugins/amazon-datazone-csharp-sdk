using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record Topic
{
    /// <summary>
    /// The subject of the resource mentioned in a notification.
    /// </summary>
    [JsonPropertyName("subject")]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("resource")]
    public required NotificationResource Resource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The role of the resource mentioned in a notification.
    /// </summary>
    [JsonPropertyName("role")]
    public required Role Role
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsGroupProfilesRequestUpdateGroupProfile
{
    /// <summary>
    /// The status of the group profile that is updated.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVariantKcqnwj Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

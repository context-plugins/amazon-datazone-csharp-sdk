using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record IdentityMapping
{
    /// <summary>
    /// The username attribute used for the identity mapping.
    /// </summary>
    [JsonPropertyName("usernameAttribute")]
    public required string UsernameAttribute
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The prefix used for the identity mapping.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prefix")]
    public string? Prefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

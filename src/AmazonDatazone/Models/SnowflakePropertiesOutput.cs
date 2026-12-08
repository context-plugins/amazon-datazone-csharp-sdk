using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record SnowflakePropertiesOutput
{
    /// <summary>
    /// The Snowflake role used to access Snowflake resources.
    /// </summary>
    [JsonPropertyName("snowflakeRole")]
    public required string SnowflakeRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("identityMapping")]
    public required IdentityMapping IdentityMapping
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("lineageSync")]
    public required LineageSyncOutput LineageSync
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the Snowflake connection.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusSnowflakePropertiesOutput Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An error message returned if the Snowflake connection failed to establish or validate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

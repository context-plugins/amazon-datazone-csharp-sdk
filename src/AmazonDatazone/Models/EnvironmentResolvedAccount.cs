using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record EnvironmentResolvedAccount
{
    /// <summary>
    /// The ID of the resolved account.
    /// </summary>
    [JsonPropertyName("awsAccountId")]
    public required string AwsAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the resolved Region.
    /// </summary>
    [JsonPropertyName("regionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the account pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceAccountPoolId")]
    public string? SourceAccountPoolId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record S3PropertiesOutput
{
    /// <summary>
    /// The Amazon S3 URI that's part of the Amazon S3 properties of a connection.
    /// </summary>
    [JsonPropertyName("s3Uri")]
    public required string S3Uri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon S3 Access Grant location ID that's part of the Amazon S3 properties of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3AccessGrantLocationId")]
    public string? S3AccessGrantLocationId { get; init; }

    /// <summary>
    /// Specifies whether to register the Amazon S3 Access Grant location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registerS3AccessGrantLocation")]
    public bool? RegisterS3AccessGrantLocation { get; init; }

    /// <summary>
    /// The status of the Amazon S3 connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusS3PropertiesOutput? Status { get; init; }

    /// <summary>
    /// The error message that gets displayed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

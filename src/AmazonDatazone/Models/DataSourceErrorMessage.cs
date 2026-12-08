using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record DataSourceErrorMessage
{
    /// <summary>
    /// The type of the error message that is returned if the operation cannot be successfully completed.
    /// </summary>
    [JsonPropertyName("errorType")]
    public required ErrorType ErrorType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The details of the error message that is returned if the operation cannot be successfully completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorDetail")]
    public string? ErrorDetail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

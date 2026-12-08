using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record IsNullExpression
{
    /// <summary>
    /// The name of the column.
    /// </summary>
    [JsonPropertyName("columnName")]
    public required string ColumnName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

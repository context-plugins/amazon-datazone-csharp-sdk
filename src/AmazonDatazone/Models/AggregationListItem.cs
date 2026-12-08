using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AggregationListItem
{
    /// <summary>
    /// An attribute on which to compute aggregations.
    /// </summary>
    [JsonPropertyName("attribute")]
    public required string Attribute
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display value of the aggregation list item. Supported values include value and glossaryTerm.name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayValue")]
    public string? DisplayValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

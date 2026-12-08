using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record RelationalFilterConfiguration
{
    /// <summary>
    /// The database name specified in the relational filter configuration for the data source.
    /// </summary>
    [JsonPropertyName("databaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The schema name specified in the relational filter configuration for the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemaName")]
    public string? SchemaName { get; init; }

    /// <summary>
    /// The filter expressions specified in the relational filter configuration for the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterExpressions")]
    public IReadOnlyList<FilterExpression>? FilterExpressions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RelationalFilterConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatabaseName.ValueEquals(other.DatabaseName)
            && SchemaName.ValueEquals(other.SchemaName)
            && FilterExpressions.ValueEquals(other.FilterExpressions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatabaseName);
        hash.AddValue(SchemaName);
        hash.AddValue(FilterExpressions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

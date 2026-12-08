using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record LineageSqlQueryRunDetails
{
    /// <summary>
    /// The query start time in the SQL query run details of a data lineage run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryStartTime")]
    public string? QueryStartTime { get; init; }

    /// <summary>
    /// The query end time in the SQL query run details of a data lineage run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryEndTime")]
    public string? QueryEndTime { get; init; }

    /// <summary>
    /// The total queries processed in the SQL query run details of a data lineage run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalQueriesProcessed")]
    public int? TotalQueriesProcessed { get; init; }

    /// <summary>
    /// The number of queries that failed in the SQL query run details of a data lineage run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numQueriesFailed")]
    public int? NumQueriesFailed { get; init; }

    /// <summary>
    /// The error message of the SQL query run details of a data lineage run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessages")]
    public IReadOnlyList<string>? ErrorMessages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LineageSqlQueryRunDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryStartTime.ValueEquals(other.QueryStartTime)
            && QueryEndTime.ValueEquals(other.QueryEndTime)
            && TotalQueriesProcessed.ValueEquals(other.TotalQueriesProcessed)
            && NumQueriesFailed.ValueEquals(other.NumQueriesFailed)
            && ErrorMessages.ValueEquals(other.ErrorMessages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryStartTime);
        hash.AddValue(QueryEndTime);
        hash.AddValue(TotalQueriesProcessed);
        hash.AddValue(NumQueriesFailed);
        hash.AddValue(ErrorMessages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

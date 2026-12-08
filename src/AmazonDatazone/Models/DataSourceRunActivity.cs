using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record DataSourceRunActivity
{
    /// <summary>
    /// The database included in the data source run activity.
    /// </summary>
    [JsonPropertyName("database")]
    public required string Database
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the data source for the data source run activity.
    /// </summary>
    [JsonPropertyName("dataSourceRunId")]
    public required string DataSourceRunId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The technical name included in the data source run activity.
    /// </summary>
    [JsonPropertyName("technicalName")]
    public required string TechnicalName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the asset included in the data source run activity.
    /// </summary>
    [JsonPropertyName("dataAssetStatus")]
    public required DataAssetStatus DataAssetStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The project ID included in the data source run activity.
    /// </summary>
    [JsonPropertyName("projectId")]
    public required string ProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the asset included in the data source run activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataAssetId")]
    public string? DataAssetId { get; init; }

    /// <summary>
    /// The technical description included in the data source run activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("technicalDescription")]
    public string? TechnicalDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public DataSourceErrorMessage? ErrorMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineageSummary")]
    public LineageInfo? LineageSummary { get; init; }

    /// <summary>
    /// The timestamp of when data source run activity was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when data source run activity was updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

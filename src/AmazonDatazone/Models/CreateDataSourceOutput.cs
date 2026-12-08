using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record CreateDataSourceOutput
{
    /// <summary>
    /// The unique identifier of the data source.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonDataZoneDataSourcesApi? Status { get; init; }

    /// <summary>
    /// The type of the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The name of the data source.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the Amazon DataZone domain in which the data source is created.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon DataZone project to which the data source is added.
    /// </summary>
    [JsonPropertyName("projectId")]
    public required string ProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the Amazon DataZone environment to which the data source publishes assets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentId")]
    public string? EnvironmentId { get; init; }

    /// <summary>
    /// The ID of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionId")]
    public string? ConnectionId { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public DataSourceConfigurationOutput? Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendation")]
    public RecommendationConfiguration? Recommendation { get; init; }

    /// <summary>
    /// Specifies whether the data source is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableSetting")]
    public EnableSetting? EnableSetting { get; init; }

    /// <summary>
    /// Specifies whether the assets that this data source creates in the inventory are to be also automatically published to the catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publishOnImport")]
    public bool? PublishOnImport { get; init; }

    /// <summary>
    /// The metadata forms attached to the assets that this data source creates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetFormsOutput")]
    public IReadOnlyList<FormOutput>? AssetFormsOutput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public ScheduleConfiguration? Schedule { get; init; }

    /// <summary>
    /// The status of the last run of this data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRunStatus")]
    public LastRunStatus? LastRunStatus { get; init; }

    /// <summary>
    /// The timestamp that specifies when the data source was last run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRunAt")]
    public DateTimeOffset? LastRunAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRunErrorMessage")]
    public DataSourceErrorMessage? LastRunErrorMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public DataSourceErrorMessage? ErrorMessage { get; init; }

    /// <summary>
    /// The timestamp of when the data source was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the data source was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDataSourceOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && Type.ValueEquals(other.Type)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && DomainId.ValueEquals(other.DomainId)
            && ProjectId.ValueEquals(other.ProjectId)
            && EnvironmentId.ValueEquals(other.EnvironmentId)
            && ConnectionId.ValueEquals(other.ConnectionId)
            && Configuration.ValueEquals(other.Configuration)
            && Recommendation.ValueEquals(other.Recommendation)
            && EnableSetting.ValueEquals(other.EnableSetting)
            && PublishOnImport.ValueEquals(other.PublishOnImport)
            && AssetFormsOutput.ValueEquals(other.AssetFormsOutput)
            && Schedule.ValueEquals(other.Schedule)
            && LastRunStatus.ValueEquals(other.LastRunStatus)
            && LastRunAt.ValueEquals(other.LastRunAt)
            && LastRunErrorMessage.ValueEquals(other.LastRunErrorMessage)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(Type);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(DomainId);
        hash.AddValue(ProjectId);
        hash.AddValue(EnvironmentId);
        hash.AddValue(ConnectionId);
        hash.AddValue(Configuration);
        hash.AddValue(Recommendation);
        hash.AddValue(EnableSetting);
        hash.AddValue(PublishOnImport);
        hash.AddValue(AssetFormsOutput);
        hash.AddValue(Schedule);
        hash.AddValue(LastRunStatus);
        hash.AddValue(LastRunAt);
        hash.AddValue(LastRunErrorMessage);
        hash.AddValue(ErrorMessage);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

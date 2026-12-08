using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record DeleteDataSourceOutput
{
    /// <summary>
    /// The ID of the data source that is deleted.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of this data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusDeleteDataSourceOutput? Status { get; init; }

    /// <summary>
    /// The type of this data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The name of the data source that is deleted.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the data source that is deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the Amazon DataZone domain in which the data source is deleted.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the project in which this data source exists and from which it's deleted.
    /// </summary>
    [JsonPropertyName("projectId")]
    public required string ProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the environemnt associated with this data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentId")]
    public string? EnvironmentId { get; init; }

    /// <summary>
    /// The ID of the connection that is deleted.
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

    /// <summary>
    /// The enable setting of the data source that specifies whether the data source is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableSetting")]
    public EnableSettingDeleteDataSourceOutput? EnableSetting { get; init; }

    /// <summary>
    /// Specifies whether the assets that this data source creates in the inventory are to be also automatically published to the catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publishOnImport")]
    public bool? PublishOnImport { get; init; }

    /// <summary>
    /// The asset data forms associated with this data source.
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
    /// The timestamp of when the data source was last run.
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
    /// The timestamp of when this data source was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when this data source was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selfGrantStatus")]
    public SelfGrantStatusOutput? SelfGrantStatus { get; init; }

    /// <summary>
    /// Specifies that the granted permissions are retained in case of a self-subscribe functionality failure for a data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retainPermissionsOnRevokeFailure")]
    public bool? RetainPermissionsOnRevokeFailure { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteDataSourceOutput? other)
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
            && SelfGrantStatus.ValueEquals(other.SelfGrantStatus)
            && RetainPermissionsOnRevokeFailure.ValueEquals(other.RetainPermissionsOnRevokeFailure)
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
        hash.AddValue(SelfGrantStatus);
        hash.AddValue(RetainPermissionsOnRevokeFailure);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

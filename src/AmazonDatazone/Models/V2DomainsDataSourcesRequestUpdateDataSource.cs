using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsDataSourcesRequestUpdateDataSource
{
    /// <summary>
    /// The name to be updated as part of the UpdateDataSource action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description to be updated as part of the UpdateDataSource action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The enable setting to be updated as part of the UpdateDataSource action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableSetting")]
    public EnableSettingVariantIszwqb? EnableSetting { get; init; }

    /// <summary>
    /// The publish on import setting to be updated as part of the UpdateDataSource action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publishOnImport")]
    public bool? PublishOnImport { get; init; }

    /// <summary>
    /// The asset forms to be updated as part of the UpdateDataSource action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetFormsInput")]
    public IReadOnlyList<FormInput>? AssetFormsInput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public ScheduleConfiguration? Schedule { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public DataSourceConfigurationInput? Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendation")]
    public RecommendationConfiguration? Recommendation { get; init; }

    /// <summary>
    /// Specifies that the granted permissions are retained in case of a self-subscribe functionality failure for a data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retainPermissionsOnRevokeFailure")]
    public bool? RetainPermissionsOnRevokeFailure { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsDataSourcesRequestUpdateDataSource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && EnableSetting.ValueEquals(other.EnableSetting)
            && PublishOnImport.ValueEquals(other.PublishOnImport)
            && AssetFormsInput.ValueEquals(other.AssetFormsInput)
            && Schedule.ValueEquals(other.Schedule)
            && Configuration.ValueEquals(other.Configuration)
            && Recommendation.ValueEquals(other.Recommendation)
            && RetainPermissionsOnRevokeFailure.ValueEquals(other.RetainPermissionsOnRevokeFailure)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(EnableSetting);
        hash.AddValue(PublishOnImport);
        hash.AddValue(AssetFormsInput);
        hash.AddValue(Schedule);
        hash.AddValue(Configuration);
        hash.AddValue(Recommendation);
        hash.AddValue(RetainPermissionsOnRevokeFailure);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

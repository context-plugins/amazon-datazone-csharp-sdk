using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsDataSourcesRequest
{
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
    /// The identifier of the Amazon DataZone project in which you want to add this data source.
    /// </summary>
    [JsonPropertyName("projectIdentifier")]
    public required string ProjectIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the Amazon DataZone environment to which the data source publishes assets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentIdentifier")]
    public string? EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The ID of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionIdentifier")]
    public string? ConnectionIdentifier { get; init; }

    /// <summary>
    /// The type of the data source. In Amazon DataZone, you can use data sources to import technical metadata of assets (data) from the source databases or data warehouses into Amazon DataZone. In the current release of Amazon DataZone, you can create and run data sources for Amazon Web Services Glue and Amazon Redshift.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// Specifies whether the data source is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableSetting")]
    public EnableSetting? EnableSetting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public ScheduleConfiguration? Schedule { get; init; }

    /// <summary>
    /// Specifies whether the assets that this data source creates in the inventory are to be also automatically published to the catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publishOnImport")]
    public bool? PublishOnImport { get; init; }

    /// <summary>
    /// The metadata forms that are to be attached to the assets that this data source works with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetFormsInput")]
    public IReadOnlyList<FormInput>? AssetFormsInput { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsDataSourcesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ProjectIdentifier.ValueEquals(other.ProjectIdentifier)
            && EnvironmentIdentifier.ValueEquals(other.EnvironmentIdentifier)
            && ConnectionIdentifier.ValueEquals(other.ConnectionIdentifier)
            && Type.ValueEquals(other.Type)
            && Configuration.ValueEquals(other.Configuration)
            && Recommendation.ValueEquals(other.Recommendation)
            && EnableSetting.ValueEquals(other.EnableSetting)
            && Schedule.ValueEquals(other.Schedule)
            && PublishOnImport.ValueEquals(other.PublishOnImport)
            && AssetFormsInput.ValueEquals(other.AssetFormsInput)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ProjectIdentifier);
        hash.AddValue(EnvironmentIdentifier);
        hash.AddValue(ConnectionIdentifier);
        hash.AddValue(Type);
        hash.AddValue(Configuration);
        hash.AddValue(Recommendation);
        hash.AddValue(EnableSetting);
        hash.AddValue(Schedule);
        hash.AddValue(PublishOnImport);
        hash.AddValue(AssetFormsInput);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

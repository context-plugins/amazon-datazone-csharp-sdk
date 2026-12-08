using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record RedshiftPropertiesOutput
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storage")]
    public RedshiftStorageProperties? Storage { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentials")]
    public RedshiftCredentials? Credentials { get; init; }

    /// <summary>
    /// Specifies whether Amaon Redshift properties has a provisioned secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isProvisionedSecret")]
    public bool? IsProvisionedSecret { get; init; }

    /// <summary>
    /// The jdbcIam URL of the Amazon Redshift properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jdbcIamUrl")]
    public string? JdbcIamUrl { get; init; }

    /// <summary>
    /// The jdbcURL of the Amazon Redshift properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jdbcUrl")]
    public string? JdbcUrl { get; init; }

    /// <summary>
    /// The redshiftTempDir of the Amazon Redshift properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redshiftTempDir")]
    public string? RedshiftTempDir { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineageSync")]
    public RedshiftLineageSyncConfigurationOutput? LineageSync { get; init; }

    /// <summary>
    /// The status in the Amazon Redshift properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusRedshiftPropertiesOutput? Status { get; init; }

    /// <summary>
    /// The Amazon Redshift database name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("databaseName")]
    public string? DatabaseName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

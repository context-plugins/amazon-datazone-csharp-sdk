using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record SparkEmrPropertiesOutput
{
    /// <summary>
    /// The compute ARN of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeArn")]
    public string? ComputeArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentials")]
    public UsernamePassword? Credentials { get; init; }

    /// <summary>
    /// The credential expiration of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialsExpiration")]
    public string? CredentialsExpiration { get; init; }

    /// <summary>
    /// The governance type of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("governanceType")]
    public GovernanceType? GovernanceType { get; init; }

    /// <summary>
    /// The instance profile ARN of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceProfileArn")]
    public string? InstanceProfileArn { get; init; }

    /// <summary>
    /// The Java virtual env of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("javaVirtualEnv")]
    public string? JavaVirtualEnv { get; init; }

    /// <summary>
    /// The livy endpoint of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("livyEndpoint")]
    public string? LivyEndpoint { get; init; }

    /// <summary>
    /// The log URI of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logUri")]
    public string? LogUri { get; init; }

    /// <summary>
    /// The Python virtual env of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pythonVirtualEnv")]
    public string? PythonVirtualEnv { get; init; }

    /// <summary>
    /// The runtime role of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimeRole")]
    public string? RuntimeRole { get; init; }

    /// <summary>
    /// The trusted certificate S3 URL of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustedCertificatesS3Uri")]
    public string? TrustedCertificatesS3Uri { get; init; }

    /// <summary>
    /// The certificate data of the EMR on EKS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateData")]
    public string? CertificateData { get; init; }

    /// <summary>
    /// The managed endpoint ARN of the EMR on EKS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedEndpointArn")]
    public string? ManagedEndpointArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedEndpointCredentials")]
    public ManagedEndpointCredentials? ManagedEndpointCredentials { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

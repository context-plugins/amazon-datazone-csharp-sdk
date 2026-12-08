using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record SparkEmrPropertiesInput
{
    /// <summary>
    /// The compute ARN of Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeArn")]
    public string? ComputeArn { get; init; }

    /// <summary>
    /// The instance profile ARN of Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceProfileArn")]
    public string? InstanceProfileArn { get; init; }

    /// <summary>
    /// The java virtual env of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("javaVirtualEnv")]
    public string? JavaVirtualEnv { get; init; }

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
    /// The certificates S3 URI of the Spark EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustedCertificatesS3Uri")]
    public string? TrustedCertificatesS3Uri { get; init; }

    /// <summary>
    /// The managed endpoint ARN of the EMR on EKS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedEndpointArn")]
    public string? ManagedEndpointArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

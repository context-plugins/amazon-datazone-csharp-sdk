using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record RedshiftCredentialConfiguration
{
    /// <summary>
    /// The ARN of a secret manager for an Amazon Redshift cluster.
    /// </summary>
    [JsonPropertyName("secretManagerArn")]
    public required string SecretManagerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

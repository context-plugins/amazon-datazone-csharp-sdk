using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record RedshiftServerlessStorage
{
    /// <summary>
    /// The name of the Amazon Redshift Serverless workgroup.
    /// </summary>
    [JsonPropertyName("workgroupName")]
    public required string WorkgroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
